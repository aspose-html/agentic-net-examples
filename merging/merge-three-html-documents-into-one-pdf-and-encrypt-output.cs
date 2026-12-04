// Merge three HTML documents into one PDF and encrypt the output using PdfRenderingOptions.Encryption.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Input HTML file paths
                string inputPath1 = "doc1.html";
                string inputPath2 = "doc2.html";
                string inputPath3 = "doc3.html";
                // Output PDF path
                string outputPath = "merged_encrypted.pdf";

                // Create sample HTML files
                System.IO.File.WriteAllText(inputPath1, "<html><body><h1>Document 1</h1><p>First document content.</p></body></html>");
                System.IO.File.WriteAllText(inputPath2, "<html><body><h1>Document 2</h1><p>Second document content.</p></body></html>");
                System.IO.File.WriteAllText(inputPath3, "<html><body><h1>Document 3</h1><p>Third document content.</p></body></html>");

                // Load HTML documents
                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(inputPath1);
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(inputPath2);
                Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(inputPath3);

                // Configure PDF rendering options with encryption
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    ownerPassword: "owner123",
                    userPassword: "user123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument | Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                options.Encryption = encryptionInfo;

                // Create PDF device
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

                // Render all documents into a single encrypted PDF
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document1, document2, document3);

                System.Console.WriteLine("PDF merged and encrypted successfully: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}