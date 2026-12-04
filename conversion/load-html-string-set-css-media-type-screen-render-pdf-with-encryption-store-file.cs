// Load HTML string, set RenderingOptions.Css.MediaType Screen, render to PDF with encryption, and store file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = "<html><head><title>Test</title></head><body><h1>Hello, World!</h1></body></html>";
                var document = new Aspose.Html.HTMLDocument(html, "about:blank");
                var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;
                var encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    "user_pwd",
                    "owner_pwd",
                    Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                options.Encryption = encryptionInfo;
                string outputPath = "output.pdf";
                var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
                document.RenderTo(device);
                System.Console.WriteLine("PDF generated successfully at " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}