using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;

namespace ShaderBuild
{
   /// <summary>
   /// Compiles one HLSL pixel shader to ps_2_0 bytecode with the shader compiler that ships with Windows
   /// (System32 d3dcompiler_47.dll), and writes the hash of the source next to it.
   /// </summary>
   [SupportedOSPlatform("windows")]
   internal static class Program
   {
      private const string EntryPoint = "main";
      private const string Profile = "ps_2_0";
      private const uint D3DCOMPILE_OPTIMIZATION_LEVEL3 = 1u << 15;
      private const int ExitCompileError = 1;
      private const int ExitUsage = 2;

      private static int Main(string[] args)
      {
         if (args.Length != 1 || !File.Exists(args[0]) || !string.Equals(Path.GetExtension(args[0]), ".hlsl", StringComparison.OrdinalIgnoreCase))
         {
            Console.Error.WriteLine("Usage: dotnet run --project tools\\ShaderBuild -- <path of an existing .hlsl file>");
            return ExitUsage;
         }
         string input = Path.GetFullPath(args[0]);
         byte[] source = StripBom(File.ReadAllBytes(input));
         ID3DBlob code = null;
         ID3DBlob errors = null;
         try
         {
            int hr = D3DCompile(source, (UIntPtr)source.Length, Path.GetFileName(input), IntPtr.Zero, IntPtr.Zero,
               EntryPoint, Profile, D3DCOMPILE_OPTIMIZATION_LEVEL3, 0, out code, out errors);
            string messages = ReadText(errors);
            if (hr < 0 || code == null)
            {
               Console.Error.WriteLine("The compiler failed with 0x" + hr.ToString("X8") + ". Nothing was written.");
               if (messages.Length > 0)
               {
                  Console.Error.WriteLine(messages);
               }
               return ExitCompileError;
            }
            if (messages.Length > 0)
            {
               Console.WriteLine(messages);
            }
            byte[] bytecode = ReadBytes(code);
            string output = Path.ChangeExtension(input, ".ps");
            string hashFile = input + ".sha256";
            File.WriteAllBytes(output, bytecode);
            File.WriteAllText(hashFile, SourceHash(input), new UTF8Encoding(false));
            Console.WriteLine("Wrote " + output + " (" + bytecode.Length + " bytes, version 0x" + BitConverter.ToUInt32(bytecode, 0).ToString("X8") + ").");
            Console.WriteLine("Wrote " + hashFile + ".");
            return 0;
         }
         finally
         {
            Release(code);
            Release(errors);
         }
      }

      /// <summary>SHA-256 of the source text with LF line endings, as 64 lowercase hex characters.</summary>
      private static string SourceHash(string path)
      {
         string text = File.ReadAllText(path).Replace("\r\n", "\n");
         using (SHA256 sha = SHA256.Create())
         {
            return Convert.ToHexString(sha.ComputeHash(new UTF8Encoding(false).GetBytes(text))).ToLowerInvariant();
         }
      }

      private static byte[] StripBom(byte[] bytes)
      {
         if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
         {
            byte[] rest = new byte[bytes.Length - 3];
            Array.Copy(bytes, 3, rest, 0, rest.Length);
            return rest;
         }
         return bytes;
      }

      private static byte[] ReadBytes(ID3DBlob blob)
      {
         int size = checked((int)blob.GetBufferSize().ToUInt64());
         byte[] bytes = new byte[size];
         Marshal.Copy(blob.GetBufferPointer(), bytes, 0, size);
         return bytes;
      }

      private static string ReadText(ID3DBlob blob)
      {
         if (blob == null)
         {
            return string.Empty;
         }
         return Encoding.ASCII.GetString(ReadBytes(blob)).TrimEnd('\0', '\r', '\n', ' ');
      }

      private static void Release(ID3DBlob blob)
      {
         if (blob != null)
         {
            Marshal.ReleaseComObject(blob);
         }
      }

      [DllImport("d3dcompiler_47.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, ExactSpelling = true)]
      [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
      private static extern int D3DCompile(
         byte[] srcData,
         UIntPtr srcDataSize,
         [MarshalAs(UnmanagedType.LPStr)] string sourceName,
         IntPtr defines,
         IntPtr include,
         [MarshalAs(UnmanagedType.LPStr)] string entryPoint,
         [MarshalAs(UnmanagedType.LPStr)] string target,
         uint flags1,
         uint flags2,
         out ID3DBlob code,
         out ID3DBlob errorMessages);

      [ComImport]
      [Guid("8BA5FB08-5195-40e2-AC58-0D989C3A0102")]
      [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
      private interface ID3DBlob
      {
         [PreserveSig]
         IntPtr GetBufferPointer();

         [PreserveSig]
         UIntPtr GetBufferSize();
      }
   }
}
