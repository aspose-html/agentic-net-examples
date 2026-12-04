// Convert EPUB to XPS with custom resolution 350 dpi and default BackgroundColor, saving to XpsRes350.xps.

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
            string inputPath = "sample.epub";
            string outputPath = "XpsRes350.xps";

            using (Stream stream = File.OpenRead(inputPath))
            {
                XpsSaveOptions options = new XpsSaveOptions();
                options.HorizontalResolution = 350;
                options.VerticalResolution = 350;
                // Default background color is used; no explicit assignment needed.

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with 350 DPI.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}