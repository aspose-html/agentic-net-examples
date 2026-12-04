// Render HTML to PNG with ScaleToPageWidth and ScaleToPageHeight flags and HorizontalResolution set to 150, then save as scaled_hres.png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "scaled_hres.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This is a sample HTML for rendering.</p></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image rendering options
            var renderOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            renderOptions.HorizontalResolution = 150;
            renderOptions.VerticalResolution = 150;
            // Scale to page width (approximation using available API)
            renderOptions.PageSetup.AdjustToWidestPage = true;

            // Create the image device with the specified output path
            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderOptions, outputPath);

            // Render the document to the image device
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}