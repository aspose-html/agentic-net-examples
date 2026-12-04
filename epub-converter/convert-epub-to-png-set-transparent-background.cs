// Convert EPUB to PNG and define a transparent background using ImageSaveOptions.BackgroundColor set to transparent.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input EPUB file (placeholder)
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string inputPath = Path.Combine(dataDir, "sample.epub");
            if (!File.Exists(inputPath))
            {
                using (FileStream fs = File.Create(inputPath))
                {
                    // Empty placeholder EPUB file
                }
            }

            // Prepare output PNG path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "output.png");

            // Open EPUB stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with transparent background
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Transparent;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion completed. PNG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}