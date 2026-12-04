// Render an HTML document to TIFF using ImageDevice with default settings and output the TIFF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content and output path
            string htmlContent = "<html><body><h1>Hello, TIFF!</h1></body></html>";
            string outputPath = "output.tiff";

            // Load document from inline HTML
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image rendering options for TIFF (default settings)
            var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Create image device with the options and output file path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);

            // Render the HTML document to the TIFF image
            new Aspose.Html.Rendering.HtmlRenderer().Render(device, document);

            Console.WriteLine("TIFF file created at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}