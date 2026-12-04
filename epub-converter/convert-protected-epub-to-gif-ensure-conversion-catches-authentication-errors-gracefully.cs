// Convert a protected EPUB to GIF and ensure the conversion routine catches authentication errors gracefully.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output GIF path
            string inputPath = "protected.epub";
            string outputDirectory = "output";
            string outputPath = Path.Combine(outputDirectory, "converted.gif");

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDirectory);

            // Open the protected EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for GIF format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.UseAntialiasing = true;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to GIF at: " + outputPath);
        }
        catch (Exception ex)
        {
            // Handle authentication or other errors gracefully
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}