using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Template;

[TestClass]
public class TemplateTests
{
    private const int StepTimeoutMs = 180_000; // 3 minutes per step

    [TestMethod]
    [TestCategory("Template")]
    public void Template_InstantiatesAndBuilds()
    {
        // Find repo root (up from test output directory)
        var repoRoot = FindRepoRoot();
        var templatePath = Path.Combine(repoRoot, "templates", "UrbanUI.App");
        var libraryProjectPath = Path.Combine(repoRoot, "src", "UrbanUI.WPF", "UrbanUI.WPF.csproj");

        // Create a unique temp folder for the test
        var testId = Guid.NewGuid().ToString("N")[..8];
        var tempFolder = Path.Combine(Path.GetTempPath(), "UrbanUITemplateTest_" + testId);
        var templateHive = Path.Combine(Path.GetTempPath(), "UrbanUITemplateHive_" + testId);
        Directory.CreateDirectory(tempFolder);
        Directory.CreateDirectory(templateHive);

        try
        {
            // Install the template from local path using an isolated hive
            var installResult = RunDotnet($"new install \"{templatePath}\" --debug:custom-hive \"{templateHive}\"", repoRoot);
            if (installResult.ExitCode != 0)
            {
                Assert.Fail($"Template install failed:\n{installResult.Output}\n{installResult.Error}");
            }

            try
            {
                // Create a new project from the template using the same hive
                var newResult = RunDotnet($"new urbanui-app -n TestApp -o \"{tempFolder}\" --debug:custom-hive \"{templateHive}\"", repoRoot);
                if (newResult.ExitCode != 0)
                {
                    Assert.Fail($"Template instantiation failed:\n{newResult.Output}\n{newResult.Error}");
                }

                // Add a Directory.Build.props to override the NuGet reference with a ProjectReference
                var directoryBuildProps = Path.Combine(tempFolder, "Directory.Build.props");
                File.WriteAllText(directoryBuildProps, $@"<Project>
  <ItemGroup>
    <PackageReference Remove=""UrbanUI.WPF"" />
    <ProjectReference Include=""{libraryProjectPath.Replace("\\", "/")}"" />
  </ItemGroup>
</Project>");

                // Build the instantiated project with node reuse disabled
                var buildResult = RunDotnet("build TestApp.csproj -c Debug --no-incremental -nodeReuse:false --disable-build-servers --nologo", tempFolder);
                if (buildResult.ExitCode != 0)
                {
                    Assert.Fail($"Build failed:\n{buildResult.Output}\n{buildResult.Error}");
                }

                // Check for warnings (we want 0)
                var output = buildResult.Output + buildResult.Error;
                var warningCount = CountWarnings(output);
                Assert.AreEqual(0, warningCount, $"Build produced {warningCount} warning(s):\n{output}");
            }
            finally
            {
                // Uninstall the template from the isolated hive
                RunDotnet($"new uninstall \"{templatePath}\" --debug:custom-hive \"{templateHive}\"", repoRoot);
            }
        }
        finally
        {
            // Clean up temp folders
            TryDeleteDirectory(tempFolder);
            TryDeleteDirectory(templateHive);
        }
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir, "UrbanUI.sln")))
            {
                return dir;
            }
            dir = Path.GetDirectoryName(dir);
        }
        throw new InvalidOperationException("Could not find repository root (UrbanUI.sln)");
    }

    private static (int ExitCode, string Output, string Error) RunDotnet(string arguments, string workingDirectory)
    {
        // Resolve dotnet path: use DOTNET_HOST_PATH if available, otherwise rely on PATH
        var dotnetPath = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");
        if (string.IsNullOrEmpty(dotnetPath) || !File.Exists(dotnetPath))
        {
            dotnetPath = "dotnet";
        }

        var psi = new ProcessStartInfo
        {
            FileName = dotnetPath,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        // Set environment variables to disable node reuse, build servers, and telemetry
        psi.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        psi.Environment["DOTNET_NOLOGO"] = "1";
        psi.Environment["DOTNET_SKIP_FIRST_TIME_EXPERIENCE"] = "1";
        psi.Environment["DOTNET_CLI_UI_LANGUAGE"] = "en";

        using var process = Process.Start(psi);
        if (process == null)
        {
            return (-1, "", "Failed to start process");
        }

        // Read stdout and stderr asynchronously to avoid deadlocks
        var outputBuilder = new StringBuilder();
        var errorBuilder = new StringBuilder();
        var outputTcs = new TaskCompletionSource<bool>();
        var errorTcs = new TaskCompletionSource<bool>();

        process.OutputDataReceived += (sender, e) =>
        {
            if (e.Data == null)
            {
                outputTcs.TrySetResult(true);
            }
            else
            {
                lock (outputBuilder)
                {
                    outputBuilder.AppendLine(e.Data);
                }
            }
        };

        process.ErrorDataReceived += (sender, e) =>
        {
            if (e.Data == null)
            {
                errorTcs.TrySetResult(true);
            }
            else
            {
                lock (errorBuilder)
                {
                    errorBuilder.AppendLine(e.Data);
                }
            }
        };

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        // Wait for process exit with timeout
        var exited = process.WaitForExit(StepTimeoutMs);

        if (!exited)
        {
            // Timeout: kill the entire process tree
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch
            {
                // If tree kill fails, kill just the process
                try { process.Kill(); } catch { }
            }

            // Wait a bit for async readers to finish after kill
            Task.WaitAll(
                new[] { outputTcs.Task, errorTcs.Task },
                TimeSpan.FromSeconds(5));

            string output, error;
            lock (outputBuilder) { output = outputBuilder.ToString(); }
            lock (errorBuilder) { error = errorBuilder.ToString(); }

            Assert.Fail($"Process timed out after {StepTimeoutMs / 1000} seconds.\nOutput:\n{output}\nError:\n{error}");
        }

        // Wait for async readers to complete (call the synchronous overload to ensure all data is flushed)
        process.WaitForExit();

        // Give a moment for async handlers to complete
        Task.WaitAll(
            new[] { outputTcs.Task, errorTcs.Task },
            TimeSpan.FromSeconds(10));

        string finalOutput, finalError;
        lock (outputBuilder) { finalOutput = outputBuilder.ToString(); }
        lock (errorBuilder) { finalError = errorBuilder.ToString(); }

        return (process.ExitCode, finalOutput, finalError);
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch
        {
            // Ignore cleanup failures
        }
    }

    private static int CountWarnings(string output)
    {
        // Count lines that contain "warning" but not "0 Warning(s)"
        var count = 0;
        foreach (var line in output.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.Contains(": warning ", StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        return count;
    }
}
