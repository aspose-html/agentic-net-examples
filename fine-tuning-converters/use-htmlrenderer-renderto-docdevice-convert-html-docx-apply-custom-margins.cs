// Use HtmlRenderer.RenderTo with a DocDevice to convert HTML to DOCX while applying custom margins.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, World!</h1><p>This is a sample HTML to DOCX conversion.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();

            var pageSize = new Aspose.Html.Drawing.Size(595, 842); // A4 size in points
            var pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(1),
                Aspose.Html.Drawing.Unit.FromInches(1),
                Aspose.Html.Drawing.Unit.FromInches(1),
                Aspose.Html.Drawing.Unit.FromInches(1));

            var page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            var device = new Aspose.Html.Rendering.Doc.DocDevice(options, "output.docx");

            document.RenderTo(device);

            Console.WriteLine("Conversion completed successfully. Output saved to output.docx");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}