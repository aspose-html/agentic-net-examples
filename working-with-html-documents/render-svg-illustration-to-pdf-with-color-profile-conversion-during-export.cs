// Render an SVG illustration to PDF and apply a color profile conversion during export.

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

            // Create a minimal SVG illustration if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""600"" height=""500"" xmlns=""http://www.w3.org/2000/svg"">
  <rect x=""50"" y=""50"" width=""200"" height=""150"" fill=""#ff6600"" />
  <circle cx=""350"" cy=""200"" r=""80"" fill=""#0066ff"" />
  <text x=""300"" y=""400"" font-family=""Arial"" font-size=""36"" fill=""#000000"" text-anchor=""middle"">Sample SVG</text>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Prepare the SVG renderer
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.White;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 500));

            // NOTE: Color profile conversion is not exposed by the Aspose.HTML PDF rendering API,
            // so no explicit setting is applied here.

            // Create the PDF device with the specified options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            // Render the SVG to PDF
            renderer.Render(device, document);

            Console.WriteLine("SVG has been successfully rendered to PDF: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}