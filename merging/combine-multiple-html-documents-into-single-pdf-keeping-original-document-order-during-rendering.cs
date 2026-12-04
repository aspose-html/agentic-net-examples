// Combine multiple HTML documents into a single PDF, keeping the original document order during rendering.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Create HTML documents with inline content
                string html1 = "<html><body><h1>Document 1</h1><p>First page content.</p></body></html>";
                string html2 = "<html><body><h1>Document 2</h1><p>Second page content.</p></body></html>";
                string html3 = "<html><body><h1>Document 3</h1><p>Third page content.</p></body></html>";

                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
                Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

                // Configure PDF rendering options
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
                options.BackgroundColor = System.Drawing.Color.White;

                // Create renderer and PDF device
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                string savePath = "Combined.pdf";
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);

                // Render the documents into a single PDF, preserving order
                renderer.Render(device, document1, document2, document3);

                System.Console.WriteLine("PDF created successfully at " + savePath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}