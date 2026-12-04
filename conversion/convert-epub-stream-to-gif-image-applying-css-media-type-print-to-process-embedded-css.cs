// Convert an EPUB stream to a GIF image while applying Css.MediaType set to Print to process embedded CSS.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Rendering;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";
            // Output GIF file path
            string outputPath = "output.gif";

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for GIF
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                // Set CSS media type to Print
                options.Css.MediaType = MediaType.Print;

                // Convert EPUB to GIF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to GIF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}