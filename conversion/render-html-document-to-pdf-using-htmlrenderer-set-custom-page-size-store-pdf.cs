// Render an HTML document to PDF using HtmlRenderer, set a custom page size, and store the resulting PDF.

using System;

namespace HTMLToPdfExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1><p>This is a test.</p></body></html>";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));

                string outputPath = "output.pdf";

                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document);

                renderer.Dispose();
                device.Dispose();
                document.Dispose();

                Console.WriteLine("PDF saved to " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}