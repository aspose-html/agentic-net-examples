// Merge several HTML documents into one PDF, using HtmlRenderer and PdfDevice, and preserve original document order.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html1 = "<html><body><h1>Document 1</h1></body></html>";
            string html2 = "<html><body><h2>Document 2</h2></body></html>";
            string html3 = "<html><body><p>Document 3</p></body></html>";

            Aspose.Html.HTMLDocument doc1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument doc2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument doc3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            string outputPath = "merged.pdf";
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);

            renderer.Render(device, doc1, doc2, doc3);

            System.Console.WriteLine($"PDF saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}