// Convert EPUB to PDF and enable PdfSaveOptions.Encryption with a user password while leaving owner password empty.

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
            // Define input EPUB file and output PDF file paths
            string inputEpubPath = "sample.epub";
            string outputPdfPath = Path.Combine("output", "sample.pdf");

            // Ensure the output directory exists
            string outputDir = Path.GetDirectoryName(outputPdfPath);
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Create a minimal sample EPUB file if it does not exist
            if (!File.Exists(inputEpubPath))
            {
                // For demonstration purposes, create an empty file.
                // In a real scenario, provide a valid EPUB file.
                File.WriteAllBytes(inputEpubPath, new byte[0]);
            }

            // Open a read stream for the EPUB file
            using (FileStream epubStream = File.OpenRead(inputEpubPath))
            {
                // Configure PDF save options with encryption
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.Encryption = new PdfEncryptionInfo(
                    userPassword: "user123",
                    ownerPassword: "",
                    permissions: PdfPermissions.PrintDocument,
                    encryptionAlgorithm: PdfEncryptionAlgorithm.RC4_128
                );

                // Convert EPUB to encrypted PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPdfPath);
            }

            Console.WriteLine("EPUB successfully converted to encrypted PDF at:");
            Console.WriteLine(outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}