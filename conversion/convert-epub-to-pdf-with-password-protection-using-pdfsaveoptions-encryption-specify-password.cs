// Convert EPUB to PDF with password protection by enabling PdfSaveOptions.Encryption and specifying a password.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output PDF file path
            string outputPath = Path.Combine("output", "sample.pdf");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a minimal EPUB file if it does not exist (for demo purposes)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open read stream for EPUB file
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure PDF save options with encryption
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                var encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    userPassword: "userPass",
                    ownerPassword: "ownerPass",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                options.Encryption = encryptionInfo;

                // Convert EPUB to encrypted PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to encrypted PDF at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}