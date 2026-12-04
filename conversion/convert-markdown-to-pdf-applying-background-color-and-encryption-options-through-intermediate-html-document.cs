// Convert a Markdown file to a PDF applying both background color and Encryption options simultaneously through an intermediate HTMLDocument.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        string sourcePath = "sample.md";
        string savePath = "output.pdf";

        // Create a minimal markdown file if it does not exist
        if (!File.Exists(sourcePath))
        {
            File.WriteAllText(sourcePath, "# Sample Markdown\n\nThis is a **test** markdown file.");
        }

        try
        {
            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options with background color and JPEG quality
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.JpegQuality = 90;

            // Set PDF encryption
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    ownerPassword: "owner123",
                    userPassword: "user123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument |
                                 Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.ExtractContent,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            options.Encryption = encryptionInfo;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown successfully converted to PDF with background color and encryption.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}