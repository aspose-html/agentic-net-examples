// Load HTML string, apply DocRenderingOptions.FontEmbeddingRule Full, render DOCX, and write file locally.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string html = "<html><body><p>Hello, World!</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var docOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            docOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            var device = new Aspose.Html.Rendering.Doc.DocDevice(docOptions, "output.docx");
            document.RenderTo(device);
            Console.WriteLine("DOCX file generated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}