// Apply password protection to generated PDF by setting Permissions property in PdfSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF encryption with passwords and permissions
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    "userPassword",               // user password
                    "ownerPassword",              // owner password
                    Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                    Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent, // permissions
                    Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            // Set up PDF save options with encryption
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.Encryption = encryptionInfo;

            // Convert HTML to encrypted PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, "protected_output.pdf");

            System.Console.WriteLine("PDF generated successfully with password protection.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}