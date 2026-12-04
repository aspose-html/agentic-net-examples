// Combine multiple HTML files into one PDF and set PdfRenderingOptions.BackgroundColor to lavender for a uniform background.

using System;
using System.IO;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML files
            string basePath = Directory.GetCurrentDirectory();
            string htmlPath1 = Path.Combine(basePath, "input1.html");
            string htmlPath2 = Path.Combine(basePath, "input2.html");
            string htmlPath3 = Path.Combine(basePath, "input3.html");
            File.WriteAllText(htmlPath1, "<html><body><h1>First Document</h1></body></html>");
            File.WriteAllText(htmlPath2, "<html><body><h1>Second Document</h1></body></html>");
            File.WriteAllText(htmlPath3, "<html><body><h1>Third Document</h1></body></html>");

            // Load HTML documents
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(htmlPath1);
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(htmlPath2);
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(htmlPath3);

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.Lavender;
            // Optional: set page size (A4)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842); // points
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize);
            options.PageSetup.AnyPage = page;

            // Create PDF device
            string outputPdfPath = Path.Combine(basePath, "combined.pdf");
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdfPath);

            // Render all documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document1, document2, document3);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}