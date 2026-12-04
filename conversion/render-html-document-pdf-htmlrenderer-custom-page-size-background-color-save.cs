// Render an HTML document to PDF with HtmlRenderer, set a custom page size and background color, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF rendering options
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            // Set custom page size (e.g., 595x842 points ~ A4)
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(595, 842));
            // Set background color
            pdfOptions.BackgroundColor = System.Drawing.Color.LightGray;

            // Output PDF file path
            string outputPath = "output.pdf";

            // Create PDF device
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render HTML to PDF
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);

            // Clean up
            renderer.Dispose();
            pdfDevice.Dispose();
            document.Dispose();
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}