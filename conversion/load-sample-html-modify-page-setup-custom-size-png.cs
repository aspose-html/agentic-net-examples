// Load sample.html, modify ImageSaveOptions.PageSetup to custom page size, then save PNG as pagesetup.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "pagesetup.png";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure image save options with custom page size
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
            options.PageSetup.AnyPage = new Page()
            {
                Size = new Size(Length.FromPixels(800), Length.FromPixels(600))
            };

            // Convert HTML to PNG with the specified page setup
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}