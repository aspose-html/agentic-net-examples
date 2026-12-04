// Convert an SVG file to PDF with PageSetup matching SVG dimensions and save the PDF.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string inputSvgPath = "sample.svg";
            string outputPdfPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""400"" height=""300""><rect width=""400"" height=""300"" fill=""red""/></svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(inputSvgPath);

            // Retrieve SVG dimensions from the root element
            var root = document.DocumentElement;
            string widthStr = root.GetAttribute("width");
            string heightStr = root.GetAttribute("height");
            int width = int.Parse(widthStr);
            int height = int.Parse(heightStr);

            // Set up PDF rendering options with page size matching SVG dimensions
            PdfRenderingOptions options = new PdfRenderingOptions();
            options.PageSetup.AnyPage = new Page(new Size(width, height));

            // Create PDF device
            PdfDevice device = new PdfDevice(options, outputPdfPath);

            // Render SVG to PDF
            SvgRenderer renderer = new SvgRenderer();
            renderer.Render(device, document);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}