// Convert a template with embedded SVG graphics to HTML and render it to PNG preserving vector quality.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML template with embedded SVG
            string htmlContent = "<!DOCTYPE html><html><body><h1>Sample SVG</h1><svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'><rect x='10' y='10' width='180' height='180' fill='lightblue' stroke='navy' stroke-width='5'/><circle cx='100' cy='100' r='80' fill='orange' stroke='red' stroke-width='3'/></svg></body></html>";

            // Load HTML content into a document (inline content, base URI is dummy)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image save options for PNG with high resolution
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.UseAntialiasing = true;

            // Output PNG path
            string outputPath = "output.png";

            // Render HTML (including SVG) to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("HTML with SVG has been rendered to PNG successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}