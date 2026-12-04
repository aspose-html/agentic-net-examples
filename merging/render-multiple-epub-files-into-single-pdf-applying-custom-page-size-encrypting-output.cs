// Render multiple EPUB files into a single PDF, applying custom page size and encrypting the output with PdfRenderingOptions.Encryption.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB files
            string[] epubPaths = new string[]
            {
                "sample1.epub",
                "sample2.epub"
            };

            // Output PDF file
            string outputPdfPath = "merged_output.pdf";

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // Custom page size
            pdfOptions.Encryption = new Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionInfo(
                "user_pwd",
                "owner_pwd",
                Aspose.Html.Rendering.Pdf.Encryption.PdfPermissions.PrintDocument,
                Aspose.Html.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm.RC4_128);

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdfPath);

            // Create EPUB renderer
            Aspose.Html.Rendering.EpubRenderer epubRenderer = new Aspose.Html.Rendering.EpubRenderer();

            // Render each EPUB into the same PDF device
            foreach (string epubPath in epubPaths)
            {
                using (FileStream epubStream = File.OpenRead(epubPath))
                {
                    epubRenderer.Render(pdfDevice, epubStream);
                }
            }

            Console.WriteLine("EPUB files have been successfully merged into PDF: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}