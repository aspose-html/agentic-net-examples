// Merge three HTML documents into one PDF with HtmlRenderer and PdfDevice, applying default settings before saving.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string code1 = "<html><body><h1>Document 1</h1></body></html>";
                string code2 = "<html><body><h1>Document 2</h1></body></html>";
                string code3 = "<html><body><h1>Document 3</h1></body></html>";

                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(code1, "about:blank");
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(code2, "about:blank");
                Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(code3, "about:blank");

                string savePath = "merged.pdf";

                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(savePath);
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

                renderer.Render(device, document1, document2, document3);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}