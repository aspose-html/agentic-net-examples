// Render three MHTML documents into a single PDF, applying PdfRenderingOptions.BackgroundColor set to light blue.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Create minimal MHTML (HTML) sample files
            string[] mhtmlPaths = { "doc1.mhtml", "doc2.mhtml", "doc3.mhtml" };
            string[] htmlContents = {
                "<html><body><h1>Document 1</h1><p>First MHTML content.</p></body></html>",
                "<html><body><h1>Document 2</h1><p>Second MHTML content.</p></body></html>",
                "<html><body><h1>Document 3</h1><p>Third MHTML content.</p></body></html>"
            };

            for (int i = 0; i < mhtmlPaths.Length; i++)
            {
                using (StreamWriter writer = new StreamWriter(mhtmlPaths[i]))
                {
                    writer.Write(htmlContents[i]);
                }
            }

            // Load the MHTML documents
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(mhtmlPaths[0]);
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(mhtmlPaths[1]);
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(mhtmlPaths[2]);

            // Configure PDF rendering options with light blue background
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = Color.LightBlue;

            // Optional: set page size (e.g., A4)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842); // points
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize);
            options.PageSetup.AnyPage = page;

            // Create PDF device
            string outputPath = "merged_output.pdf";
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render all three documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document1, document2, document3);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}