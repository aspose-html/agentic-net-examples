// Configure PdfSaveOptions to embed fonts and set document permissions before converting MHTML to PDF.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf.Encryption;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input MHTML file and output PDF path
            string inputPath = Path.Combine("Input", "sample.mhtml");
            string outputPath = Path.Combine("Output", "result.pdf");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the source MHTML file for reading
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // NOTE: Font embedding is not configurable in Aspose.HTML PDF options.
                // Set document permissions via encryption settings
                pdfOptions.Encryption = new PdfEncryptionInfo(
                    userPassword: "user123",
                    ownerPassword: "owner123",
                    permissions: PdfPermissions.PrintDocument | PdfPermissions.ModifyContent,
                    encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128);

                // Convert MHTML to PDF with the configured options
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}