// Convert EPUB to PNG and validate the output by comparing calculated hash with expected value stored in metadata.

using System;
using System.IO;
using System.Security.Cryptography;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file path and output PNG path
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(dataDir, "sample.epub");
            string pngPath = Path.Combine(outputDir, "result.png");

            // Ensure a sample EPUB file exists (placeholder minimal file)
            if (!File.Exists(epubPath))
            {
                // Create an empty file as placeholder; in real scenario, provide a valid EPUB.
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Set image save options for PNG format
            ImageSaveOptions options = new ImageSaveOptions();
            options.Format = ImageFormat.Png;
            // Optional: set resolution
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert EPUB to PNG
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, pngPath);
            }

            // Compute SHA256 hash of the generated PNG
            byte[] pngBytes = File.ReadAllBytes(pngPath);
            string actualHash;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(pngBytes);
                actualHash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }

            // Expected hash (should be obtained from metadata; placeholder value used here)
            string expectedHash = "expected_hash_placeholder";

            // Validate hash
            if (string.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Validation succeeded: hash matches expected value.");
            }
            else
            {
                Console.WriteLine($"Validation failed: expected {expectedHash}, but got {actualHash}.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}