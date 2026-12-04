// Combine HTML documents into a single PDF specifying a rendering timeout of 60 seconds using HtmlRenderer.Render with TimeSpan.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "combined.pdf";

            string html1 = "<html><body><h1>Document 1</h1><p>First document content.</p></body></html>";
            string html2 = "<html><body><h1>Document 2</h1><p>Second document content.</p></body></html>";
            string html3 = "<html><body><h1>Document 3</h1><p>Third document content.</p></body></html>";

            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);

            System.TimeSpan timeout = System.TimeSpan.FromSeconds(60);
            renderer.Render(device, timeout, document1, document2, document3);

            System.Console.WriteLine("PDF created at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}