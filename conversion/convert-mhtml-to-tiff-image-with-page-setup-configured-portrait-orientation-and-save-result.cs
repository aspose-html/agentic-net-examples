// Convert MHTML to TIFF image with ImageSaveOptions.PageSetup configured for portrait orientation and save result.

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
            // Define input and output paths
            string inputPath = "sample.mhtml";
            string outputPath = "output.tiff";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                // Simple HTML content wrapped as MHTML (not fully compliant, but serves as placeholder)
                string htmlContent = "<html><body><h1>Sample MHTML</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Open the source MHTML file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

                // Set up page size for portrait orientation (height > width)
                options.PageSetup.AnyPage = new Page(
                    new Size(
                        Length.FromPixels(800),   // width
                        Length.FromPixels(1200)   // height
                    )
                );

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML has been successfully converted to TIFF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}