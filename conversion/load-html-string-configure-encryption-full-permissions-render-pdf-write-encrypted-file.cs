// Load HTML string, configure PdfRenderingOptions.Encryption with full permissions, render PDF, and write encrypted file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";
                string baseUri = "about:blank";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                    new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                        "userpwd",
                        "ownerpwd",
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyContent |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ModifyTextAnnotations |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.FillForm |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContentWithDisabilities |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.AssembleDocument |
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintingQuality,
                        Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

                options.Encryption = encryptionInfo;

                string outputPath = "encrypted.pdf";
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

                document.RenderTo(device);

                System.Console.WriteLine("PDF generated and encrypted at: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}