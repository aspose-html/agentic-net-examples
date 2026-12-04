// Load an EPUB file and convert it to PNG using ImageSaveOptions with ImageFormat.Png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file path (ensure this file exists)
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.epub");

            // Define output directory and PNG file path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "output.png");

            // Open EPUB file stream
            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Configure image save options for PNG format
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"Conversion completed. PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}