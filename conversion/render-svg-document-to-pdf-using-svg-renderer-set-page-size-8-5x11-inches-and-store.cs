// Render an SVG document to PDF via SvgRenderer, set PdfRenderingOptions.PageSetup.AnyPage to 8.5x11 inches, and store.

public class Program
{
    public static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";

            // Load SVG document from inline content
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            // Create SVG renderer
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Output PDF path
            string savePath = "output.pdf";

            // Configure PDF rendering options with 8.5x11 inches page size (612x792 points)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(612, 792));

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);

            // Render SVG to PDF
            renderer.Render(device, document);

            System.Console.WriteLine("SVG successfully rendered to PDF: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}