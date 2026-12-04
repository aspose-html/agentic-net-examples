// Render an EPUB document to PDF with EpubRenderer, enable encryption via PdfRenderingOptions, and save the encrypted PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string epubPath = "sample.epub";
            // Output encrypted PDF file path
            string pdfPath = "encrypted_output.pdf";

            // Open EPUB file stream
            Stream epubStream = File.OpenRead(epubPath);

            // Configure PDF rendering options with encryption
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo encryptionInfo = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                ownerPassword: "ownerPass",
                userPassword: "userPass",
                permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);
            options.Encryption = encryptionInfo;

            // Create PDF device with the specified options
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            // Render EPUB to encrypted PDF
            Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer();
            renderer.Render(device, epubStream);

            // Clean up
            epubStream.Close();

            Console.WriteLine("EPUB has been successfully rendered to an encrypted PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}