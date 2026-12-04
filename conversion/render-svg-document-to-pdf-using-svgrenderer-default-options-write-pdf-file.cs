// Render an SVG document to PDF using SvgRenderer with default options and write the resulting PDF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgCode = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgCode);
            string savePath = "output.pdf";

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 800));

            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);
            var renderer = new Aspose.Html.Rendering.SvgRenderer();

            renderer.Render(device, document);

            System.Console.WriteLine("PDF saved to " + savePath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}