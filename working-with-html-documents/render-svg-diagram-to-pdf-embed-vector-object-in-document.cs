// Render an SVG diagram to a PDF and embed it as a vector object within the document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string svgPath = "sample.svg";
            string pdfPath = "output.pdf";

            // Create a minimal SVG file
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Set PDF rendering options (page size A4)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, pdfPath);

            // Render SVG to PDF (vector)
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();
            renderer.Render(pdfDevice, svgDoc);

            Console.WriteLine("SVG has been successfully rendered to PDF: " + Path.GetFullPath(pdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}