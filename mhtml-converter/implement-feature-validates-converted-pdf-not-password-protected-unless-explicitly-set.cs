// Implement a feature that validates that the converted PDF is not password protected unless explicitly set.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Output PDF path
            string outputPdfPath = Path.Combine(Path.GetTempPath(), "output.pdf");

            // Flag to indicate whether encryption should be applied
            bool applyEncryption = false; // Change to true to set a password

            // Prepare PDF save options
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            if (applyEncryption)
            {
                // Set encryption (owner password, user password, permissions, algorithm)
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo =
                    new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                        userPassword: "user123",
                        ownerPassword: "owner123",
                        permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                        encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
                pdfOptions.Encryption = encryptionInfo;
            }

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            // Validate that the PDF is not password protected unless encryption was set
            string pdfText = File.ReadAllText(outputPdfPath, Encoding.ASCII);
            bool containsEncrypt = pdfText.Contains("/Encrypt");

            if (!applyEncryption && containsEncrypt)
            {
                Console.WriteLine("Validation failed: PDF is encrypted but encryption was not requested.");
            }
            else if (applyEncryption && !containsEncrypt)
            {
                Console.WriteLine("Validation failed: PDF is not encrypted despite encryption being requested.");
            }
            else
            {
                Console.WriteLine("PDF encryption validation succeeded.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}