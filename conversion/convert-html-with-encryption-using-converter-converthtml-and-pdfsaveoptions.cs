// Use Converter.ConvertHTML with an HTML string and PdfSaveOptions configured for encryption to produce a secured PDF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";
            string baseUri = "about:blank";
            string outputPath = "secured_output.pdf";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    ownerPassword: "owner123",
                    userPassword: "user123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                                 Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            options.Encryption = encryptionInfo;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}