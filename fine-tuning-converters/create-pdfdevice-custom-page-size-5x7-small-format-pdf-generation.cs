// Create a PdfDevice with custom page size of 5 by 7 inches for small‑format PDF generation.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<html><body><h1>Small‑Format PDF</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Configure PDF rendering options with a 5 × 7 inch page (360 pt × 504 pt)
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(360, 504));

            // Output file path
            string outputPath = Path.Combine(Environment.CurrentDirectory, "small-format.pdf");

            // Create PDF device
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render HTML to PDF
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            // Clean up
            renderer.Dispose();
            device.Dispose();
            document.Dispose();

            Console.WriteLine($"PDF generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}