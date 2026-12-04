// Merge multiple HTML documents into a single PDF with HtmlRenderer, enable encryption via PdfRenderingOptions, and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><body><h1>Document 1</h1><p>This is the first document.</p></body></html>";
            string html2 = "<html><body><h1>Document 2</h1><p>This is the second document.</p></body></html>";
            string html3 = "<html><body><h1>Document 3</h1><p>This is the third document.</p></body></html>";

            // Load HTML documents from strings
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(html2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(html3, "about:blank");

            // Create HTML renderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Configure PDF rendering options with encryption
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                ownerPassword: "owner_pwd",
                userPassword: "user_pwd",
                permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument | Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            pdfOptions.Encryption = encryptionInfo;

            // Output PDF path
            string outputPath = "merged.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render multiple HTML documents into a single PDF
            renderer.Render(pdfDevice, document1, document2, document3);

            System.Console.WriteLine("Merged PDF created successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}