// Combine multiple HTML files into a single PDF and apply PdfRenderingOptions.BackgroundColor set to coral to enhance visual contrast.

using System;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><body><h1>First Document</h1></body></html>";
            string html2 = "<html><body><h2>Second Document</h2></body></html>";
            string html3 = "<html><body><p>Third Document content.</p></body></html>";
            string baseUri = "about:blank";

            // Load HTML documents from strings
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, baseUri);
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, baseUri);
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, baseUri);

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size
            options.BackgroundColor = Color.Coral; // Set background color to coral

            // Create PDF device with output path
            string outputPath = "combined.pdf";
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render all documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document1, document2, document3);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}