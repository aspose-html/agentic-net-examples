// Configure ImageSaveOptions.PageSetup margins to 5mm, convert HTML to margin5mm.gif.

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
            // Define input HTML and output image paths
            string htmlPath = "sample.html";
            string outputPath = "margin5mm.gif";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Sample Content</h1><p>This is a test.</p></body></html>");
            }

            // Configure image save options with GIF format and 5mm margins
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.PageSetup.AnyPage = new Page(
                new Size(800, 600),
                new Margin(
                    Unit.FromMillimeters(5),
                    Unit.FromMillimeters(5),
                    Unit.FromMillimeters(5),
                    Unit.FromMillimeters(5)));

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to GIF with the specified margins
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}