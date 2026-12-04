// Set ImageSaveOptions.PageSetup to custom dimensions of 800x600 pixels before converting EPUB to PNG, saving the image.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (ensure the file exists)
            string inputPath = "sample.epub";
            // Output PNG file path
            string outputPath = "output.png";

            // Open the EPUB file stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with custom page size 800x600 pixels
                ImageSaveOptions options = new ImageSaveOptions();
                options.PageSetup.AnyPage = new Page()
                {
                    Size = new Size(Length.FromPixels(800), Length.FromPixels(600))
                };

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}