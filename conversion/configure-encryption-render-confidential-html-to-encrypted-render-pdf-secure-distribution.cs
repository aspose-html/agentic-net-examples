// Configure PdfRenderingOptions with Encryption, render confidential.html to EncryptedRender.pdf for secure distribution.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "confidential.html";
            string pdfPath = "EncryptedRender.pdf";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Confidential Content</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user_pwd",
                "owner_pwd",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            options.Encryption = encryptionInfo;

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);
            document.RenderTo(device);

            System.Console.WriteLine("PDF rendered and encrypted successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}