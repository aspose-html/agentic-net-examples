// Convert an EPUB to PNG with ImageSaveOptions.BackgroundColor set to transparent, preserving original transparency.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Image;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input EPUB file and output PNG file paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "output.png");

            // Ensure the data directory exists
            Directory.CreateDirectory(dataDir);

            // Open the EPUB file stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with transparent background
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
                options.BackgroundColor = Color.Transparent;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PNG: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}