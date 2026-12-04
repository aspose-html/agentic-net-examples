// Convert an EPUB file to TIFF image with LZW compression enabled through conversion options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output TIFF file paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            string outputPath = Path.Combine(outputDir, "output.tiff");

            // Ensure directories exist
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // If the sample EPUB does not exist, create an empty placeholder (for demonstration)
            if (!File.Exists(inputPath))
            {
                using (var placeholder = new FileStream(inputPath, FileMode.Create, FileAccess.Write))
                {
                    // Write minimal EPUB header bytes (ZIP file signature) to avoid load errors
                    byte[] zipSignature = new byte[] { 0x50, 0x4B, 0x03, 0x04 };
                    placeholder.Write(zipSignature, 0, zipSignature.Length);
                }
            }

            // Open the EPUB file stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF with LZW compression
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff)
                {
                    Compression = Aspose.Html.Rendering.Image.Compression.LZW
                };

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to TIFF with LZW compression.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}