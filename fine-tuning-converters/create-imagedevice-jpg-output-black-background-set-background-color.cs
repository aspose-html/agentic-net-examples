// Create an ImageDevice for JPG output with a black background by setting RenderingOptions.BackgroundColor.

using System;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            // Create HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options with black background
            Aspose.Html.Rendering.Image.ImageRenderingOptions renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            renderingOptions.BackgroundColor = System.Drawing.Color.Black;
            renderingOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            // Output file path
            string outputPath = "output.jpg";

            // Create image device for JPEG output
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);

            // Render the document to the image device
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            Console.WriteLine("Image saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}