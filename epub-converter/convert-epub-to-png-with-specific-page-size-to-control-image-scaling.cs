// Convert EPUB to PNG with ImageSaveOptions defining a specific page size to control image scaling.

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
            // Input EPUB file
            string inputPath = "sample.epub";
            // Ensure the sample file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Output PNG file
            string outputPath = "output.png";

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with specific page size and resolution
                ImageSaveOptions options = new ImageSaveOptions();
                // Define page size (e.g., 800x600 pixels)
                Page page = new Page()
                {
                    Size = new Size(Length.FromPixels(800), Length.FromPixels(600))
                };
                options.PageSetup.AnyPage = page;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PNG: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}