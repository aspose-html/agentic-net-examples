// Merge HTML files into one PDF and set a rendering timeout of 45 seconds using HtmlRenderer.Render with TimeSpan.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><body><h1>First Document</h1><p>This is the first HTML snippet.</p></body></html>";
            string html2 = "<html><body><h2>Second Document</h2><p>This is the second HTML snippet.</p></body></html>";
            string html3 = "<html><body><h3>Third Document</h3><p>This is the third HTML snippet.</p></body></html>";

            // Create HTMLDocument instances from inline content
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            // Configure PDF rendering options (optional)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF path
            string outputPath = "merged.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Create renderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Render with a 45‑second timeout
            renderer.Render(device, TimeSpan.FromSeconds(45), document1, document2, document3);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}