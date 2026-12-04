// Merge multiple HTML documents into a single PDF, set a custom page size via PdfRenderingOptions, and save.

using System;
using System.Drawing;

namespace AsposeHtmlMergeExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML contents
                string html1 = "<html><body><h1>Document 1</h1><p>This is the first document.</p></body></html>";
                string html2 = "<html><body><h1>Document 2</h1><p>This is the second document.</p></body></html>";
                string html3 = "<html><body><h1>Document 3</h1><p>This is the third document.</p></body></html>";

                // Create HTMLDocument instances from inline HTML
                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
                Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

                // Configure PDF rendering options with custom page size (e.g., 595x842 points ~ A4)
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
                options.BackgroundColor = System.Drawing.Color.AliceBlue;

                // Output PDF path
                string savePath = "merged.pdf";

                // Create PDF device
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);

                // Render multiple documents into a single PDF
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document1, document2, document3);

                // Clean up
                renderer.Dispose();
                device.Dispose();
                document1.Dispose();
                document2.Dispose();
                document3.Dispose();

                Console.WriteLine("PDF merged successfully: " + savePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}