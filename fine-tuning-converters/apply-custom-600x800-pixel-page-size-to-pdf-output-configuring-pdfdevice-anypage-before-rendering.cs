// Apply a custom 600x800 pixel page size to PDF output by configuring PdfDevice.AnyPage before rendering.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>";
            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF rendering options with custom page size (600x800 pixels)
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 800));

            // Define output PDF path
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.pdf");

            // Create PDF device
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render HTML to PDF
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);

            Console.WriteLine($"PDF successfully created at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}