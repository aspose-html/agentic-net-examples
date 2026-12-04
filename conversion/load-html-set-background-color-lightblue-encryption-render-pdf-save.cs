// Load HTML, set PdfRenderingOptions.BackgroundColor to LightBlue and Encryption, render to PDF, and save.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Create a minimal HTML file if it does not exist
                string htmlPath = "sample.html";
                if (!System.IO.File.Exists(htmlPath))
                {
                    System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
                }

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                // Configure PDF rendering options
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.BackgroundColor = System.Drawing.Color.LightBlue;

                // Set PDF encryption
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                    new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                        "user",
                        "owner",
                        Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                        Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                options.Encryption = encryptionInfo;

                // Create PDF device and render
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, "output.pdf");
                document.RenderTo(device);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}