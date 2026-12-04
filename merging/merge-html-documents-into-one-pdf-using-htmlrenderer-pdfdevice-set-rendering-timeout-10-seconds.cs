// Merge HTML documents into one PDF using HtmlRenderer and PdfDevice and set a rendering timeout of 10 seconds.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><body><h1>Document 1</h1><p>First page content.</p></body></html>";
            string html2 = "<html><body><h1>Document 2</h1><p>Second page content.</p></body></html>";
            string html3 = "<html><body><h1>Document 3</h1><p>Third page content.</p></body></html>";

            // Create HTMLDocument instances from inline HTML
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            // Configure PDF rendering options (optional page size)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points

            // Output PDF path
            string outputPath = "merged.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Create renderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Render with a timeout of 10 seconds
            renderer.Render(device, TimeSpan.FromSeconds(10), document1, document2, document3);

            // Cleanup
            renderer.Dispose();
            device.Dispose();
            document1.Dispose();
            document2.Dispose();
            document3.Dispose();

            Console.WriteLine("PDF merged successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}