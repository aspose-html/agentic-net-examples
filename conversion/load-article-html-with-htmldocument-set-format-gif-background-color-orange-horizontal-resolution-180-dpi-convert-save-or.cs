// Load article.html using HTMLDocument, set format to GIF, set BackgroundColor to Orange, set HorizontalResolution to 180 DPI, convert and save orange_180.gif.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "article.html";
            string outputPath = "orange_180.gif";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Hello, World!</h1></body></html>");
            }

            // Configure image save options
            var options = new ImageSaveOptions(ImageFormat.Gif);
            options.BackgroundColor = Color.Orange;
            options.HorizontalResolution = 180;
            options.VerticalResolution = 180;

            // Load the HTML document
            var document = new HTMLDocument(htmlPath);

            // Convert HTML to GIF image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}