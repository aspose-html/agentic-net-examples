// Render an SVG document to PDF using SvgRenderer, apply custom margins through PdfRenderingOptions, and write the PDF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal SVG file
            string svgPath = "sample.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            System.IO.File.WriteAllText(svgPath, svgContent);

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Prepare the renderer
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Define output PDF path
            string pdfPath = "output.pdf";

            // Set up PDF rendering options with custom margins
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842); // Approx. A4 size in points
            Aspose.Html.Drawing.Margin margins = new Aspose.Html.Drawing.Margin(50, 50, 50, 50); // Left, Top, Right, Bottom
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margins);
            options.PageSetup.AnyPage = page;

            // Create PDF device and render
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);
            renderer.Render(device, document);

            System.Console.WriteLine("SVG has been rendered to PDF successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}