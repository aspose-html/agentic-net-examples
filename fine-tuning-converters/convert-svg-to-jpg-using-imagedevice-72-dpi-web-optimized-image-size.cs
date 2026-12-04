// Convert SVG to JPG using ImageDevice, specifying 72 DPI resolution for web‑optimized image size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG file
            string svgPath = "sample.svg";
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Output JPEG path
            string outputPath = "output.jpg";

            // Configure image rendering options for JPEG with 72 DPI
            var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            renderingOptions.UseAntialiasing = true;
            renderingOptions.HorizontalResolution = 72;
            renderingOptions.VerticalResolution = 72;

            // Create image device
            var device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);

            // Load SVG document
            var svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Render SVG to JPEG
            svgDocument.RenderTo(device);

            Console.WriteLine("SVG has been successfully converted to JPEG at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}