// Render an HTML document to PDF using HtmlRenderer, set custom page size and custom margins, then store PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<html><body><h1>Hello, PDF!</h1></body></html>";

            // Load HTML into a document (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Configure PDF rendering options with custom page size and margins
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            // Page size: 595x842 points (approx A4), margins: 50 points on each side
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(595, 842),
                new Aspose.Html.Drawing.Margin(50, 50, 50, 50));

            // Output PDF file path
            string outputPath = "output.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render HTML to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            // Clean up
            renderer.Dispose();
            device.Dispose();
            document.Dispose();

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}