// Convert EPUB to PDF with encryption enabled and assign a user password using PdfSaveOptions.Encryption.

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
            string inputPath = "sample.epub";
            string outputPath = "encrypted_output.pdf";

            // Open the EPUB file as a read-only stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure PDF save options with encryption
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                PdfEncryptionInfo encryptionInfo = new PdfEncryptionInfo(
                    ownerPassword: "ownerPassword123",
                    userPassword: "userPassword123",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                pdfOptions.Encryption = encryptionInfo;

                // Convert EPUB to encrypted PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to encrypted PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}