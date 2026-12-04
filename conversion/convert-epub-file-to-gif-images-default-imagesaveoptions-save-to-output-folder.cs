// Convert an EPUB file to GIF images using default ImageSaveOptions and save to output folder.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output directory
            string inputPath = "sample.epub";
            string outputDir = "output";

            // Ensure the output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Open the EPUB file as a stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Create default image save options for GIF format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

                // Define the output path (folder or file name as required by the API)
                string outputPath = Path.Combine(outputDir, "result.gif");

                // Convert EPUB to GIF images
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to GIF completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during EPUB to GIF conversion: " + ex.Message);
        }
    }
}