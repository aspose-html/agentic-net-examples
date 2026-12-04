// Load sample.html, enable UseAntialiasing and set HorizontalResolution to 200 DPI, then save PNG as aa_horiz_200.png.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "aa_horiz_200.png";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image rendering options
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            options.UseAntialiasing = true;
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Create an image device for PNG output
            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);

            // Render the document to the image device
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}