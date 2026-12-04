// Load sample.html, modify PageSetup, embed all fonts, set HorizontalResolution 190 DPI, then save DOCX as doc_pagesetup_embed_all_horiz_190.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "sample.html";
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            Aspose.Html.Rendering.Doc.DocRenderingOptions options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();

            // Set page size to 8.5 x 11 inches
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(11)));

            // Embed all fonts
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Set horizontal resolution to 190 DPI
            options.HorizontalResolution = 190;

            string savePath = "doc_pagesetup_embed_all_horiz_190.docx";

            Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(options, savePath);

            document.RenderTo(device);

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}