// Instantiate ImageRenderingOptions, set AnyPage to Size(20,20), render HTML to PNG, then save as anypage_render.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";

            // Create HTML document from content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20));

            // Create image device with output file path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "anypage_render.png");

            // Render the document to PNG
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}