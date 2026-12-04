// Convert EPUB to XPS with custom resolution 275 dpi and PageSetup height 1100 pixels, saving to XpsRes275Height.xps.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output XPS file path
            string outputPath = "XpsRes275Height.xps";

            // Open the EPUB file as a read stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Create XPS save options with custom resolution and page size
                XpsSaveOptions options = new XpsSaveOptions();
                options.HorizontalResolution = 275;
                options.VerticalResolution = 275;
                // Set page height to 1100 pixels (width set to 800 pixels as an example)
                options.PageSetup.AnyPage = new Page(new Size(Length.FromPixels(800), Length.FromPixels(1100)));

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