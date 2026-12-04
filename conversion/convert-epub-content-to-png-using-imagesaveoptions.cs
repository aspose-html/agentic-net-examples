// Convert EPUB content to PNG using ImageSaveOptions with ImageFormat.Png, creating epubImage.png.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output PNG file paths
            string dataDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "epubImage.png");

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input EPUB file not found: {inputPath}");
                return;
            }

            // Create ImageSaveOptions with PNG format
            ImageSaveOptions options = new ImageSaveOptions();
            options.Format = ImageFormat.Png;

            // Open the EPUB file as a stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"EPUB has been converted to PNG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}