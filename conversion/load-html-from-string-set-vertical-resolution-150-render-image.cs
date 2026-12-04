// Load HTML from string, set ImageSaveOptions.VerticalResolution to 150, and render to verticalRes.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content and output path
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            string outputPath = "verticalRes.png";

            // Configure image save options with vertical resolution
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.VerticalResolution = 150;

            // Load HTML from string (inline content) using base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert HTML to PNG with the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}