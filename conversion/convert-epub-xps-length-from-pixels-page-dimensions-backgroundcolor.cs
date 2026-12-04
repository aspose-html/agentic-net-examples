// Convert EPUB to XPS with Length.FromPixels for page dimensions and default BackgroundColor, saving to XpsPixelDimensions.xps.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "XpsPixelDimensions.xps";

            // Open the EPUB file as a read stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure XPS save options with pixel-based page dimensions
                XpsSaveOptions options = new XpsSaveOptions();
                options.PageSetup.AnyPage = new Page(
                    new Size(
                        Length.FromPixels(800),
                        Length.FromPixels(600)
                    )
                );
                // Use default background color (white)
                options.BackgroundColor = System.Drawing.Color.White;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}