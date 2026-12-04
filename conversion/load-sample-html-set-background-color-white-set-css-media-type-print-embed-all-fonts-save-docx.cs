// Load sample.html, set BackgroundColor white, set Css.MediaType to Print, and embed all fonts, then save DOCX as doc_bg_white_css_embed_all.docx.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string documentPath = "sample.html";
            if (!File.Exists(documentPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(documentPath, sampleContent);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Set body background color to white
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            body.Style.BackgroundColor = "white";

            // Configure rendering options
            Aspose.Html.Rendering.Doc.DocRenderingOptions options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Save as DOCX
            string savePath = "doc_bg_white_css_embed_all.docx";
            Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(options, savePath);
            document.RenderTo(device);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}