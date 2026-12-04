// Convert a Markdown file to a PDF with Encryption enabled and custom background color set to ivory through an intermediate HTMLDocument.

using System;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.md";
            string savePath = "output.pdf";

            // Convert Markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = Color.Ivory;

            // Set PDF encryption
            PdfEncryptionInfo encryptionInfo = new PdfEncryptionInfo(
                ownerPassword: "ownerPass",
                userPassword: "userPass",
                permissions: PdfPermissions.PrintDocument | PdfPermissions.ExtractContent,
                encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128);
            options.Encryption = encryptionInfo;

            // Convert HTML to encrypted PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}