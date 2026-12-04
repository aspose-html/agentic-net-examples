// Convert an SVG file to PDF with Encryption enabled and JpegQuality set to 80, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Configure PDF save options with JPEG quality and encryption
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            pdfOptions.JpegQuality = 80;

            // Set encryption (user password, owner password, permissions, algorithm)
            var permissions = Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument;
            var encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                userPassword: "user",
                ownerPassword: "owner",
                permissions: permissions,
                encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            pdfOptions.Encryption = encryptionInfo;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, pdfOptions, outputPath);

            Console.WriteLine("SVG has been successfully converted to encrypted PDF with JPEG quality 80.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}