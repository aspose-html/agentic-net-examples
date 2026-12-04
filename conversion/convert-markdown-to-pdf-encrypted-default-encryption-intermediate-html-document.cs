// Convert a Markdown file to a PDF encrypted with the default Encryption setting enabled through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output PDF file paths
            string sourcePath = "sample.md";
            string outputPath = "output.pdf";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options with encryption
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                ownerPassword: "ownerPassword",
                userPassword: "userPassword",
                permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                             Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            // Convert HTMLDocument to encrypted PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown has been successfully converted to an encrypted PDF at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}