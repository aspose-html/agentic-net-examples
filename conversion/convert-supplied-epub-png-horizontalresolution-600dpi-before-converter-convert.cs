// Convert supplied EPUB to PNG with HorizontalResolution set to 600 DPI before calling Converter.ConvertEPUB.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output PNG paths
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            string outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output");
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(outputDir, "output.png");

            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);

            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input EPUB file not found at: {inputPath}");
                return;
            }

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with 600 DPI resolution
                ImageSaveOptions options = new ImageSaveOptions();
                options.HorizontalResolution = 600;
                options.VerticalResolution = 600;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine($"EPUB successfully converted to PNG at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}