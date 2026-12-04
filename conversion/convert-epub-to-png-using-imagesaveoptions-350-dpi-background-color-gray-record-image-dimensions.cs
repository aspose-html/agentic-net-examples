// Convert an EPUB to PNG with ImageSaveOptions configured for 350 DPI and background color gray, then record image dimensions.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Ensure the input EPUB file exists (placeholder - will cause error if missing)
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input EPUB not found at: {inputPath}");
                return;
            }

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions();
            options.HorizontalResolution = 350;
            options.VerticalResolution = 350;
            options.BackgroundColor = System.Drawing.Color.Gray;

            // Convert EPUB to PNG
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Load the generated PNG and record its dimensions
            using (Image img = Image.FromFile(outputPath))
            {
                Console.WriteLine($"Image dimensions: {img.Width}x{img.Height}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}