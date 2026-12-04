// Create a batch processing method that accepts a list of EPUB paths and outputs corresponding GIF files.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample EPUB file paths (replace with actual paths as needed)
            var epubFiles = new List<string>
            {
                "sample1.epub",
                "sample2.epub"
            };

            // Output directory for GIF files
            string outputDir = "output_gifs";

            ConvertEpubBatch(epubFiles, outputDir);

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertEpubBatch(List<string> epubPaths, string outputDirectory)
    {
        // Ensure the output directory exists
        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        foreach (var epubPath in epubPaths)
        {
            try
            {
                // Open the EPUB file as a stream
                using (FileStream stream = File.OpenRead(epubPath))
                {
                    // Prepare output GIF file path
                    string outputPath = Path.Combine(
                        outputDirectory,
                        Path.GetFileNameWithoutExtension(epubPath) + ".gif");

                    // Configure image save options for GIF format
                    var options = new Aspose.Html.Saving.ImageSaveOptions(
                        Aspose.Html.Rendering.Image.ImageFormat.Gif);

                    // Perform the conversion
                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                }

                Console.WriteLine($"Converted '{epubPath}' to GIF successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to convert '{epubPath}': {ex.Message}");
            }
        }
    }
}