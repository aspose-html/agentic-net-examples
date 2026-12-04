// Load sample.html, set Css.MediaType to Print and modify PageSetup together, then save PNG as css_pagesetup.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;
using Aspose.Html.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "css_pagesetup.png";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Modify page setup (example: A4 size with 2 cm margins)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page();
            options.PageSetup.AnyPage.Size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromCentimeters(21),
                Aspose.Html.Drawing.Unit.FromCentimeters(29.7));
            options.PageSetup.AnyPage.Margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromCentimeters(2));

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}