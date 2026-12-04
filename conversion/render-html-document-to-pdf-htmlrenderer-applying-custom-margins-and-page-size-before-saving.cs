// Render an HTML document to PDF with HtmlRenderer, applying custom margins and a custom page size before saving.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // HTML content to render
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1><p>This is a sample PDF generated from HTML.</p></body></html>";

            // Load HTML document (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Define custom margins (0.5 inches on each side)
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(0.5),
                Aspose.Html.Drawing.Length.FromInches(0.5),
                Aspose.Html.Drawing.Length.FromInches(0.5),
                Aspose.Html.Drawing.Length.FromInches(0.5));

            // Define custom page size (8.5 x 11 inches)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5),
                Aspose.Html.Drawing.Length.FromInches(11));

            // Create page with size and margins
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);

            // Set up PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = page;

            // Output PDF path
            string pdfPath = "output.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            // Render HTML to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            // Clean up
            renderer.Dispose();
            device.Dispose();
            document.Dispose();

            Console.WriteLine("PDF successfully saved to " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}