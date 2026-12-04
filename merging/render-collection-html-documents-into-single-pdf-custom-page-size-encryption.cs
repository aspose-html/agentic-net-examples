// Render a collection of HTML documents into a single PDF and apply custom page size and encryption.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "merged.pdf";

            // Sample HTML contents
            string html1 = "<html><body><h1>Document 1</h1><p>First page.</p></body></html>";
            string html2 = "<html><body><h1>Document 2</h1><p>Second page.</p></body></html>";
            string html3 = "<html><body><h1>Document 3</h1><p>Third page.</p></body></html>";

            Aspose.Html.HTMLDocument doc1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument doc2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument doc3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user_pwd",
                "owner_pwd",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            renderer.Render(device, doc1, doc2, doc3);

            // Dispose resources
            renderer.Dispose();
            device.Dispose();
            doc1.Dispose();
            doc2.Dispose();
            doc3.Dispose();

            Console.WriteLine("PDF created successfully at " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}