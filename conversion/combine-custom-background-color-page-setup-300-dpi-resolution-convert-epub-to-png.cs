// Combine custom background color, page setup, and 300 DPI resolution in ImageSaveOptions, then convert EPUB to PNG.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (ensure this file exists)
            string epubPath = "sample.epub";
            // Output PNG file (Aspose will generate page-indexed files if multiple pages)
            string outputPath = "output.png";

            using (Stream stream = File.OpenRead(epubPath))
            {
                // Configure image save options
                ImageSaveOptions options = new ImageSaveOptions();
                options.BackgroundColor = System.Drawing.Color.LightGray;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Set custom page size (e.g., 800x600 pixels)
                Page page = new Page();
                page.Size = new Size(Length.FromPixels(800), Length.FromPixels(600));
                options.PageSetup.AnyPage = page;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                Console.WriteLine("EPUB conversion to PNG completed successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}