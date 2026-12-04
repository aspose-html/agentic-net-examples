// Use HtmlRenderer.RenderToPdf with custom page size options derived from pixel measurements.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            // Base URI for the HTML content
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Define custom page size in pixels (e.g., 800x600)
            int pageWidthPx = 800;
            int pageHeightPx = 600;
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(pageWidthPx, pageHeightPx);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize);

            // Set PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = page;
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render HTML to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document);

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}