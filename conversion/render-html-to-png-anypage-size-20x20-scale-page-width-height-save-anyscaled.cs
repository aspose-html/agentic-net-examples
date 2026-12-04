// Render HTML to PNG with AnyPage Size(20,20) and ScaleToPageWidth and ScaleToPageHeight flags, then save as anyscaled.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            // Output PNG file path
            string outputPath = "anyscaled.png";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure rendering options
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(20, 20));
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageWidth |
                                                  Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageHeight;

            // Create image device with the options and output path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            // Render HTML to PNG
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}