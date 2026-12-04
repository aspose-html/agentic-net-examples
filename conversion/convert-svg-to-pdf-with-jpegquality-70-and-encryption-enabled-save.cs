// Convert an SVG file to PDF with JpegQuality 70 and Encryption enabled, then save.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Configure PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.JpegQuality = 70;

            // Enable encryption
            PdfEncryptionInfo encryptionInfo = new PdfEncryptionInfo(
                userPassword: "user",
                ownerPassword: "owner",
                permissions: PdfPermissions.PrintDocument,
                encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128);
            options.Encryption = encryptionInfo;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF with JPEG quality 70 and encryption.");
            Console.WriteLine($"Output file: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}