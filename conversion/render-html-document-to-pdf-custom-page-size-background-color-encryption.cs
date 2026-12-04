// Render an HTML document to PDF via HtmlRenderer, apply custom page size, background color, and encryption, then save.

using System;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Create renderer
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Set up PDF rendering options
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Custom page size (e.g., 612x792 points for 8.5x11 inches)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(612, 792));

            // Background color
            options.BackgroundColor = System.Drawing.Color.AliceBlue;

            // Encryption settings
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user_pwd",
                "owner_pwd",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            // Output PDF file path
            string outputPath = "output.pdf";

            // Create PDF device
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render HTML to PDF
            renderer.Render(device, document);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}