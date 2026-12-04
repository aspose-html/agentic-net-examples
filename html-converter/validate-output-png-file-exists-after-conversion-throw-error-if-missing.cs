// Validate that the output PNG file exists after conversion and throw an error if missing.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input EPUB file path and output PNG file path
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.epub");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Ensure a sample EPUB file exists (create an empty placeholder if missing)
            if (!File.Exists(inputPath))
            {
                // Create an empty file as a placeholder; real conversion requires a valid EPUB
                using (FileStream fs = File.Create(inputPath))
                {
                    // No content needed for this example
                }
            }

            // Open the EPUB file as a stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Set image save options for PNG format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Validate that the output PNG file exists
            if (!File.Exists(outputPath))
            {
                throw new Exception("Conversion failed: output PNG file was not created at " + outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PNG. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}