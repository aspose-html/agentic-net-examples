// Convert an SVG file to PDF with PageSetup matching SVG viewport to avoid whitespace, then save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input SVG file path
            string inputSvgPath = "sample.svg";
            // Output PDF file path
            string outputPdfPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string minimalSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""800"" height=""600"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""800"" height=""600"" fill=""lightblue"" />
  <circle cx=""400"" cy=""300"" r=""100"" fill=""orange"" />
</svg>";
                File.WriteAllText(inputSvgPath, minimalSvg);
            }

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputSvgPath);

            // Determine page size from SVG viewport (width/height attributes)
            int pageWidth = 800;  // default width
            int pageHeight = 600; // default height

            Aspose.Html.Dom.Element rootElement = document.DocumentElement;
            if (rootElement != null)
            {
                string widthAttr = rootElement.GetAttribute("width");
                string heightAttr = rootElement.GetAttribute("height");

                if (!string.IsNullOrEmpty(widthAttr) && int.TryParse(widthAttr, out int w))
                {
                    pageWidth = w;
                }

                if (!string.IsNullOrEmpty(heightAttr) && int.TryParse(heightAttr, out int h))
                {
                    pageHeight = h;
                }
            }

            // Set up PDF rendering options with matching page size
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(pageWidth, pageHeight));

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdfPath);

            // Render SVG to PDF
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();
            renderer.Render(device, document);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}