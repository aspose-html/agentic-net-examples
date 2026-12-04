// Generate a PDF from multiple HTML strings by sequentially rendering each document to the same PdfDevice.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // HTML content strings
            string html1 = "<html><body><h1>First Document</h1><p>This is the first page.</p></body></html>";
            string html2 = "<html><body><h1>Second Document</h1><p>This is the second page.</p></body></html>";
            string html3 = "<html><body><h1>Third Document</h1><p>This is the third page.</p></body></html>";

            // Create HTMLDocument instances from inline HTML
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            // Rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF path
            string savePath = "CombinedOutput.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);

            // Render all documents sequentially into the same PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document1, document2, document3);

            Console.WriteLine("PDF generated successfully at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}