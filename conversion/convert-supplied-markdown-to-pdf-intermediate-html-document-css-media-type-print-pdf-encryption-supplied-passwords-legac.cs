// Convert supplied Markdown to PDF through an intermediate HTMLDocument with Css.MediaType set to Print and PdfSaveOptions.Encryption configured from supplied passwords and documented legacy RC4 permissions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file, output PDF file, and passwords
            string markdownPath = "sample.md";
            string pdfPath = "output.pdf";
            string ownerPassword = "owner123";
            string userPassword = "user123";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a **sample** markdown document.");
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Prepare PDF save options with Print media type and RC4 encryption
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    ownerPassword: ownerPassword,
                    userPassword: userPassword,
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            options.Encryption = encryptionInfo;

            // Convert the HTMLDocument to PDF with the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("Markdown has been successfully converted to encrypted PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}