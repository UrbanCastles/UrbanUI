# ShaderBuild

A small console tool that compiles the LiquidGlass pixel shader. It loads the shader compiler that ships with Windows, `C:\Windows\System32\d3dcompiler_47.dll`, in its own process and calls `D3DCompile` with profile `ps_2_0`, entry point `main` and optimization level 3. Nothing is downloaded and no copy of the compiler is kept in the repository.

Run it by hand from the repository root after you change the HLSL source:

```
dotnet run --project tools\ShaderBuild -- src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.hlsl
```

On success it writes two files next to the source, and both are committed:

- `LiquidGlass.ps`, the compiled bytecode. The library embeds it as the resource `UrbanUI.WPF.Shaders.LiquidGlass.ps`.
- `LiquidGlass.hlsl.sha256`, the SHA-256 of the HLSL text with LF line endings, as 64 lowercase hex characters without a trailing newline. `LiquidGlassShaderTests` compares it with the source, so an edit that was not recompiled fails the tests.

Exit codes: 0 on success, 1 when the compiler rejects the shader (the message is printed and the existing files are left alone), 2 for a missing or wrong argument.

The tool is not in `UrbanUI.sln`, it is not part of the library build, and nothing from it goes into the NuGet package. Normal builds and tests only need the committed `.ps` file. On a machine with the Windows SDK, `fxc /T ps_2_0 /E main /O3 /Fo LiquidGlass.ps LiquidGlass.hlsl` gives the same result; create the `.sha256` file with the rule above.
