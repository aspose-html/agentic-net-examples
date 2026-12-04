// Render the final HTML to PNG with transparent background using appropriate rendering options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1 style='color:red;'>Hello, World!</h1></body></html>";
            // Output PNG file path
            string outputPath = "output.png";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure rendering options
            var renderOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            renderOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));
            renderOptions.BackgroundColor = System.Drawing.Color.Transparent;

            // Create image device with the options and output path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderOptions, outputPath);

            // Render the document to PNG
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            System.Console.WriteLine("HTML has been rendered to PNG successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}