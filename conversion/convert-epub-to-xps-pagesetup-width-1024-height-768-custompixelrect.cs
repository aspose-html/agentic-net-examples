// Convert EPUB to XPS with PageSetup width set to 1024 pixels and height to 768 pixels, saving to CustomPixelRect.xps.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path (replace with an actual file if needed)
            string inputPath = "sample.epub";
            // Output XPS file path
            string outputPath = "CustomPixelRect.xps";

            // Open the EPUB file as a read stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure XPS save options with custom page size
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromPixels(1024),
                        Aspose.Html.Drawing.Length.FromPixels(768)
                    )
                );
                // Optional: set background color
                options.BackgroundColor = Color.White;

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