// Create ImageDevice with output path "image5.png", configure PageSetup.PageLayoutOptions with ScaleToPageHeight, render HTML, then save as image5.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.ScaleToPageHeight;

            // Create image device with output path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, "image5.png");

            // Render HTML to image
            document.RenderTo(device);

            Console.WriteLine("Image saved to image5.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}