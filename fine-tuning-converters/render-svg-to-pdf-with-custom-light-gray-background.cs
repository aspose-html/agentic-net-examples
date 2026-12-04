// Render an SVG to PDF with a custom background color of light gray using PdfDevice.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string svgPath = "sample.svg";
            string pdfPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""600"" height=""500"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""600"" height=""500"" fill=""red"" />
  <circle cx=""300"" cy=""250"" r=""100"" fill=""blue"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Prepare the renderer and PDF rendering options
            var renderer = new Aspose.Html.Rendering.SvgRenderer();
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.LightGray;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(600, 500));

            // Create PDF device and render
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);
            renderer.Render(device, document);

            Console.WriteLine("SVG has been successfully rendered to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}