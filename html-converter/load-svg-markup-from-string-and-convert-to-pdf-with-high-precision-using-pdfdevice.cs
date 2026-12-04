// Load SVG markup from a string and convert it to PDF with high precision using PdfDevice.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // SVG markup to be converted
            string svgCode = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'><rect width='200' height='200' fill='orange'/></svg>";

            // Load SVG document from the string
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgCode);

            // Configure PDF rendering options for high precision
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderingOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            renderingOptions.HorizontalResolution = 300;
            renderingOptions.VerticalResolution = 300;
            renderingOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            // Output PDF file path
            string savePath = "output.pdf";

            // Create PDF device with the rendering options
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(renderingOptions, savePath);

            // Render the SVG document to PDF
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();
            renderer.Render(device, document);

            Console.WriteLine($"PDF successfully saved to '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}