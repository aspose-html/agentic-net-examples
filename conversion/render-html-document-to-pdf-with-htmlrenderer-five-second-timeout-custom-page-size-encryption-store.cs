// Render an HTML document to PDF with HtmlRenderer, apply a five-second timeout, custom page size, and encryption, then store.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";
            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF rendering options
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            // Custom page size (A4: 595x842 points)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            // Encryption settings
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user_pwd",
                "owner_pwd",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            // Output PDF path
            string outputPath = "output.pdf";

            // Create PDF device
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Renderer with a 5‑second timeout
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document, TimeSpan.FromSeconds(5));

            // Clean up
            renderer.Dispose();
            device.Dispose();
            document.Dispose();

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}