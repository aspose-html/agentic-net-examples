// Load HTML string, configure PdfRenderingOptions.JpegQuality 75, set BackgroundColor Beige, render PDF, and write.

using System;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // HTML content to convert
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            renderOptions.JpegQuality = 75;
            renderOptions.BackgroundColor = Color.Beige;

            // Output PDF file path
            string pdfPath = "output.pdf";

            // Create PDF device with the rendering options
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(renderOptions, pdfPath);

            // Render the document to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}