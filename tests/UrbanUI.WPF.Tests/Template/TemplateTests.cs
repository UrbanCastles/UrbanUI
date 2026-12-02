using System;
using System.Diagnostics;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Template;

[TestClass]
public class TemplateTests
{
    [TestMethod]
    [TestCategory("Template")]
    public void Template_InstantiatesAndBuilds()
    {
        // Find repo root (up from test output directory)
        var repoRoot = FindRepoRoot();
        var templatePath = Path.Combine(repoRoot, "templates", "UrbanUI.App");
        var libraryProjectPath = Path.Combine(repoRoot, "src", "UrbanUI.WPF", "UrbanUI.WPF.csproj");

        // Create a unique temp folder for the test
        var tempFolder = Path.Combine(Path.GetTempPath(), "UrbanUITemplateTest_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Install the template from local path
            var installResult = RunDotnet($"new install \"{templatePath}\"", repoRoot);
            if (installResult.ExitCode != 0)
            {
                Assert.Fail($"Template install failed:\n{installResult.Output}\n{installResult.Error}");
            }

            try
            {
                // Create a new project from the template
                var newResult = RunDotnet($"new urbanui-app -n TestApp -o \"{tempFolder}\"", repoRoot);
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

                // Build the instantiated project
                var buildResult = RunDotnet("build TestApp.csproj -c Debug --no-incremental", tempFolder);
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
                // Uninstall the template
                RunDotnet($"new uninstall \"{templatePath}\"", repoRoot);
            }
        }
        finally
        {
            // Clean up temp folder
            try
            {
                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, recursive: true);
                }
            }
            catch
            {
                // Ignore cleanup failures
            }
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
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi);
        if (process == null)
        {
            return (-1, "", "Failed to start process");
        }

        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit(120_000); // 2 minutes timeout

        return (process.ExitCode, output, error);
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
