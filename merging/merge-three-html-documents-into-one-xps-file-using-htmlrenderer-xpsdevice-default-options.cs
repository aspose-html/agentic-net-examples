// Merge three HTML documents into one XPS file using HtmlRenderer and XpsDevice with default options.

class Program
{
    static void Main()
    {
        try
        {
            string html1 = "<html><body><h1>Document 1</h1></body></html>";
            string html2 = "<html><body><h1>Document 2</h1></body></html>";
            string html3 = "<html><body><h1>Document 3</h1></body></html>";

            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            string outputPath = "merged_output.xps";

            Aspose.Html.Rendering.Xps.XpsDevice device = new Aspose.Html.Rendering.Xps.XpsDevice(outputPath);

            renderer.Render(device, document1, document2, document3);

            System.Console.WriteLine("Merged XPS file saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}