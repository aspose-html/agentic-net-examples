// Convert EPUB to XPS with PageSetup height set to 2000 pixels and width to 1500 pixels, saving to LargePixelSize.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output XPS file path
            string outputPath = "LargePixelSize.xps";

            // Open the EPUB file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure XPS save options with custom page size
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromPixels(1500),
                        Aspose.Html.Drawing.Length.FromPixels(2000)));

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}