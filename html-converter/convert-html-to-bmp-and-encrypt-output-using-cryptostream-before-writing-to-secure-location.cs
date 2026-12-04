// Convert HTML to BMP and encrypt the output using CryptoStream before writing to a secure location.

using System;
using System.IO;
using System.Security.Cryptography;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Output");
            System.IO.Directory.CreateDirectory(outputDir);

            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Set up BMP image save options
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                // Define BMP output path
                string bmpPath = System.IO.Path.Combine(outputDir, "output.bmp");

                // Convert HTML to BMP file
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, bmpPath);
            }

            // Encrypt the BMP file using AES and CryptoStream
            string encryptedPath = System.IO.Path.Combine(outputDir, "output_encrypted.bin");

            // Example key and IV (for demonstration only; use secure generation in real scenarios)
            byte[] key = new byte[32]; // 256-bit key
            byte[] iv = new byte[16];  // 128-bit IV
            for (int i = 0; i < key.Length; i++) key[i] = (byte)i;
            for (int i = 0; i < iv.Length; i++) iv[i] = (byte)(i + 1);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (FileStream inputFile = File.OpenRead(System.IO.Path.Combine(outputDir, "output.bmp")))
                using (FileStream outputFile = File.Create(encryptedPath))
                using (CryptoStream cryptoStream = new CryptoStream(outputFile, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    inputFile.CopyTo(cryptoStream);
                }
            }

            Console.WriteLine("HTML converted to BMP and encrypted successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}