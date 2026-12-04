// Convert an SVG file to PDF with Encryption enabled and save the encrypted PDF.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string sourcePath = "sample.svg";
            string outputPath = "encrypted.pdf";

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

            // Configure PDF save options with encryption
            var options = new PdfSaveOptions();
            var encryptionInfo = new PdfEncryptionInfo(
                userPassword: "userPass",
                ownerPassword: "ownerPass",
                permissions: PdfPermissions.PrintDocument,
                encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128);
            options.Encryption = encryptionInfo;

            // Convert SVG to encrypted PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine($"SVG file '{sourcePath}' was successfully converted to encrypted PDF '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}