// Render an EPUB document to PDF using EpubRenderer, set custom page size, background color, and encryption, then store PDF.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with your actual file if needed)
            string inputEpubPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.epub");
            // Ensure a sample EPUB exists (minimal placeholder)
            if (!File.Exists(inputEpubPath))
            {
                // Create an empty file as placeholder; real EPUB content should be provided.
                File.WriteAllBytes(inputEpubPath, new byte[0]);
            }

            // Output PDF path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPdfPath = Path.Combine(outputDir, "converted.pdf");

            // Open EPUB stream
            using (Stream epubStream = File.OpenRead(inputEpubPath))
            {
                // Configure PDF rendering options
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

                // Set custom page size (e.g., 800x600 pixels)
                pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600));

                // Set background color
                pdfOptions.BackgroundColor = System.Drawing.Color.AliceBlue;

                // Set encryption
                pdfOptions.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                    userPassword: "user_pwd",
                    ownerPassword: "owner_pwd",
                    permissions: Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                    encryptionAlgorithm: Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

                // Create PDF device with the options and output path
                Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(
                    pdfOptions,
                    outputPdfPath);

                // Render EPUB to PDF
                Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer();
                renderer.Render(pdfDevice, epubStream);
            }

            Console.WriteLine("EPUB has been successfully rendered to PDF:");
            Console.WriteLine(outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}