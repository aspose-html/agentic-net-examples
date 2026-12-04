// Load sample.html, set BackgroundColor light gray, embed all fonts, modify PageSetup, then save DOCX as doc_bg_gray_embed_all_pagesetup.docx.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string documentPath = "sample.html";
            string savePath = "doc_bg_gray_embed_all_pagesetup.docx";

            // Create a minimal sample.html if it does not exist
            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose.HTML!</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Set background color of the body to light gray
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            body.Style.BackgroundColor = "lightgray";

            // Configure rendering options
            Aspose.Html.Rendering.Doc.DocRenderingOptions options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.BackgroundColor = System.Drawing.Color.LightGray;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(11)));

            // Render to DOCX
            Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(options, savePath);
            document.RenderTo(device);

            Console.WriteLine("Document successfully saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}