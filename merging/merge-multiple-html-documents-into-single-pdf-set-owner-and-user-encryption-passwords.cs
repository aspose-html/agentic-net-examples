// Merge several HTML documents into one PDF and set PdfRenderingOptions.Encryption passwords for owner and user.

namespace AsposeHtmlMergeExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Prepare input HTML files
                string basePath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "InputHtml");
                System.IO.Directory.CreateDirectory(basePath);
                string docPath1 = System.IO.Path.Combine(basePath, "doc1.html");
                string docPath2 = System.IO.Path.Combine(basePath, "doc2.html");
                string docPath3 = System.IO.Path.Combine(basePath, "doc3.html");
                System.IO.File.WriteAllText(docPath1, "<html><body><h1>Document 1</h1><p>First document content.</p></body></html>");
                System.IO.File.WriteAllText(docPath2, "<html><body><h1>Document 2</h1><p>Second document content.</p></body></html>");
                System.IO.File.WriteAllText(docPath3, "<html><body><h1>Document 3</h1><p>Third document content.</p></body></html>");

                // Load HTML documents
                Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(docPath1);
                Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(docPath2);
                Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(docPath3);

                // Configure PDF rendering with encryption
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    "user_pwd",
                    "owner_pwd",
                    Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                options.Encryption = encryptionInfo;

                // Output PDF path
                string outputPdf = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "merged_output.pdf");

                // Create PDF device
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdf);

                // Render all documents into a single PDF
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document1, document2, document3);

                System.Console.WriteLine("PDF created successfully at: " + outputPdf);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}