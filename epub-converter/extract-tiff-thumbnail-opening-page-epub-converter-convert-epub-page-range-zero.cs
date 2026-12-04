// Extract a TIFF thumbnail of the opening page from an EPUB using Converter.ConvertEPUB with page range set to zero.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (ensure this file exists in the working directory)
            string inputPath = "sample.epub";
            // Output TIFF thumbnail path
            string outputPath = "thumbnail.tiff";

            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                // Set page size for the thumbnail (e.g., 200x200 pixels)
                options.PageSetup.AnyPage = new Page(
                    new Size(Length.FromPixels(200), Length.FromPixels(200)),
                    new Margin(0)
                );

                // Convert the first page (page range zero) of the EPUB to a TIFF thumbnail
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Thumbnail saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}