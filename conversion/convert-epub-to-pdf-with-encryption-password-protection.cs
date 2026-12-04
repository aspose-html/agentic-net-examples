// Convert EPUB to PDF while enabling PdfSaveOptions.Encryption with a password for document protection.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.epub");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Configure PDF save options with encryption
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                    new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                        ownerPassword: "owner123",
                        userPassword: "user123",
                        permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                        encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                options.Encryption = encryptionInfo;

                // Convert EPUB to encrypted PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to encrypted PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}