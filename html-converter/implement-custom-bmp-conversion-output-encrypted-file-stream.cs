// Implement a custom ICreateStreamProvider that directs BMP conversion output to an encrypted file stream.

using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;

class EncryptedStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // Keep streams for later reading.
        stream.Flush();
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML input
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Output encrypted BMP file path
            string outputPath = "output_encrypted.bmp";

            // Set image save options for BMP format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Create custom stream provider
            using (var provider = new EncryptedStreamProvider())
            {
                // Convert HTML to BMP using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, provider);

                // Retrieve the generated image bytes
                if (provider.Streams.Count == 0)
                    throw new InvalidOperationException("No output streams were created.");

                var resultStream = provider.Streams[0];
                resultStream.Position = 0;
                byte[] imageBytes = resultStream.ToArray();

                // Simple AES encryption (key and IV are hard‑coded for demo purposes)
                byte[] key = new byte[32];
                byte[] iv = new byte[16];
                for (int i = 0; i < key.Length; i++) key[i] = (byte)(i + 1);
                for (int i = 0; i < iv.Length; i++) iv[i] = (byte)(i + 1);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    using (CryptoStream cryptoStream = new CryptoStream(fileStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(imageBytes, 0, imageBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }
                }

                Console.WriteLine($"BMP image was converted and encrypted to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}