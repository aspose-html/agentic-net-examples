// Convert EPUB to JPEG and compute SHA256 hash of the output file to verify integrity.

using System;
using System.IO;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input and output paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "output.jpg");

            // Ensure a placeholder EPUB file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Set image save options for JPEG
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(
                    Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Compute SHA256 hash of the generated JPEG
            using (FileStream resultStream = File.OpenRead(outputPath))
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(resultStream);
                string hashString = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                Console.WriteLine($"SHA256 hash of '{outputPath}': {hashString}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}