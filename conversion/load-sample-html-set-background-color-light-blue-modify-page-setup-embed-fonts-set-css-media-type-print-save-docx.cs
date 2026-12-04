// Load sample.html, set BackgroundColor light blue, modify PageSetup, embed all fonts, set Css.MediaType to Print, then save DOCX as doc_bg_blue_pagesetup_css_embed_all.docx.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering;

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
                File.WriteAllText(documentPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Set background color of the body to light blue
            HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];
                body.Style.BackgroundColor = "lightblue";
            }

            // Configure rendering options for DOCX output
            Aspose.Html.Rendering.Doc.DocRenderingOptions options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();

            // Set page size (8x11 inches)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(11)));

            // Embed all fonts
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Define output path
            string savePath = "doc_bg_blue_pagesetup_css_embed_all.docx";

            // Render to DOCX
            Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(options, savePath);
            document.RenderTo(device);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}