// Apply a custom background color to all outputs by passing a shared RenderingOptions instance to each device.

using System;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><body><h1>First Document</h1></body></html>";
            string html2 = "<html><body><h1>Second Document</h1></body></html>";
            string html3 = "<html><body><h1>Third Document</h1></body></html>";
            string baseUri = "about:blank";

            // Load documents
            var document1 = new Aspose.Html.HTMLDocument(html1, baseUri);
            var document2 = new Aspose.Html.HTMLDocument(html2, baseUri);
            var document3 = new Aspose.Html.HTMLDocument(html3, baseUri);

            // Shared rendering options with custom background color
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = Color.LightBlue;

            // Optional page setup
            var size = new Aspose.Html.Drawing.Size(595, 842); // A4 size in points
            var page = new Aspose.Html.Drawing.Page(size);
            options.PageSetup.AnyPage = page;

            // Renderer
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Devices sharing the same options
            var device1 = new Aspose.Html.Rendering.Pdf.PdfDevice(options, "output1.pdf");
            var device2 = new Aspose.Html.Rendering.Pdf.PdfDevice(options, "output2.pdf");

            // Render documents
            renderer.Render(device1, document1, document3); // first PDF contains doc1 and doc3
            renderer.Render(device2, document2);           // second PDF contains doc2

            System.Console.WriteLine("PDF files generated with custom background color.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}