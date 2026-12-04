// Convert EPUB to GIF and confirm output correctness by matching its hash with a known good checksum.

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output GIF paths
            string inputPath = "sample.epub";
            string outputPath = "output.gif";

            // Ensure the input file exists (create an empty placeholder if missing)
            if (!File.Exists(inputPath))
            {
                using (File.Create(inputPath)) { }
            }

            // Open the EPUB file as a stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for GIF format
                var options = new Aspose.Html.Saving.ImageSaveOptions(
                    Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.UseAntialiasing = true;

                // Convert EPUB to GIF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Verify the output by comparing its SHA256 hash with a known checksum
            if (!File.Exists(outputPath))
            {
                Console.WriteLine("Conversion failed: output file not found.");
                return;
            }

            byte[] fileBytes = File.ReadAllBytes(outputPath);
            byte[] hashBytes;
            using (SHA256 sha256 = SHA256.Create())
            {
                hashBytes = sha256.ComputeHash(fileBytes);
            }

            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashBytes)
                sb.Append(b.ToString("x2"));
            string computedHash = sb.ToString();

            // Known good checksum (replace with the actual expected value)
            const string knownChecksum = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

            if (string.Equals(computedHash, knownChecksum, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine("Hash matches the known checksum.");
            else
                Console.WriteLine($"Hash does not match. Computed: {computedHash}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}