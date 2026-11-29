using System;
using System.IO;
using System.Security.Cryptography;

internal static class PrepararTablas
{
    private const int Length = 77982;
    private const string Digest = "1F1D4760419202BB5672F0C428CE51E456B5D08FBAEC8F371D043FD94E01C36B";

    public static int Main(string[] args)
    {
        try
        {
            string destination = args.Length > 1 ? args[1] :
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bcpack-tables.bin");
            if (File.Exists(destination))
            {
                if (HasExpectedHash(destination)) return 0;
                throw new IOException("Las tablas existentes son de otra version. Muevelas antes de continuar.");
            }

            string input;
            if (args.Length > 0)
                input = args[0];
            else
            {
                Console.WriteLine("Arrastra aqui el victory.exe de VIctory-LITE v5.3 o tu archivo bcpack-tables.bin.");
                input = Console.ReadLine();
            }

            input = (input ?? "").Trim().Trim('"');
            if (input.Length == 0 || !File.Exists(input))
                throw new IOException("No se encontro el archivo indicado.");
            if (new FileInfo(input).Length > 128L * 1024 * 1024)
                throw new IOException("Indica el ejecutable del motor o el archivo de tablas, no un ZIP ni el EXE del juego.");

            if (!Extract(input, destination))
                throw new IOException("Este archivo no contiene las tablas esperadas. Prueba con el victory.exe original de VIctory-LITE v5.3.");
            Console.WriteLine("Tablas preparadas y verificadas con SHA256.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }

    private static string Hex(byte[] bytes)
    {
        return BitConverter.ToString(bytes).Replace("-", "");
    }

    private static bool HasExpectedHash(string path)
    {
        if (new FileInfo(path).Length != Length) return false;
        using (var sha = SHA256.Create())
        using (var input = File.OpenRead(path))
            return Hex(sha.ComputeHash(input)) == Digest;
    }

    private static bool Extract(string input, string destination)
    {
        byte[] bytes = File.ReadAllBytes(input);
        using (var sha = SHA256.Create())
        {
            for (int offset = 0; offset <= bytes.Length - Length; offset++)
            {
                uint prefix = 2166136261u;
                unchecked
                {
                    for (int index = 0; index < 16; index++)
                        prefix = (prefix ^ bytes[offset + index]) * 16777619u;
                }
                if (prefix != 0x42485805u) continue;
                if (Hex(sha.ComputeHash(bytes, offset, Length)) != Digest) continue;
                using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write))
                    output.Write(bytes, offset, Length);
                return true;
            }
        }
        return false;
    }
}
