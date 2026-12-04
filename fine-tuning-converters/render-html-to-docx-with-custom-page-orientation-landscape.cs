// Render HTML to DOCX with custom page orientation set to Landscape via DocRenderingOptions.

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, World!</h1><p>This is a sample document.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(11.69),
                Aspose.Html.Drawing.Length.FromInches(8.27));
            var page = new Aspose.Html.Drawing.Page(pageSize);
            options.PageSetup.AnyPage = page;
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            string outputPath = "output.docx";
            var device = new Aspose.Html.Rendering.Doc.DocDevice(options, outputPath);
            document.RenderTo(device);

            System.Console.WriteLine("DOCX file created at " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}