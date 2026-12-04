// Convert an SVG file to PDF with BackgroundColor set to LightGray and save the PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string pdfPath = "output.pdf";

            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""red"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.LightGray;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            var renderer = new Aspose.Html.Rendering.SvgRenderer();
            renderer.Render(device, document);

            Console.WriteLine("SVG has been successfully converted to PDF: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}