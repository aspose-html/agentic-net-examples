// Convert an EPUB file to PNG images with a custom DPI setting via appropriate save options.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input EPUB file and output directory
            string inputPath = "sample.epub";
            string outputDir = "output_images";

            // Ensure the output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Verify the input file exists
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input EPUB file not found: {inputPath}");
                return;
            }

            // Open the EPUB file stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure image save options with custom DPI
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 300; // DPI horizontally
                options.VerticalResolution = 300;   // DPI vertically

                // Convert EPUB to PNG images (one image per page) into the output directory
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputDir);
            }

            Console.WriteLine("EPUB conversion to PNG completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}