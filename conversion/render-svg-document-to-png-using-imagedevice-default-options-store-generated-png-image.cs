// Render an SVG document to PNG using ImageDevice with default options and store the generated PNG image.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PNG paths
            string svgPath = "sample.svg";
            string pngPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document as an HTMLDocument
            var document = new Aspose.Html.HTMLDocument(svgPath);

            // Create an ImageDevice for PNG output
            var device = new Aspose.Html.Rendering.Image.ImageDevice(pngPath);

            // Render the SVG to PNG
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            // Clean up
            device.Dispose();
            renderer.Dispose();

            Console.WriteLine("SVG has been successfully rendered to PNG: " + pngPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}