// Combine multiple EPUB files into a single PDF using EpubRenderer and PdfDevice with custom page size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB files (replace with actual paths or create sample files)
            string[] epubFiles = new string[]
            {
                "sample1.epub",
                "sample2.epub"
            };

            // Ensure sample EPUB files exist (create empty placeholder files for demonstration)
            foreach (var path in epubFiles)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllBytes(path, new byte[0]);
                }
            }

            // Output PDF path
            string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "CombinedOutput.pdf");

            // Configure PDF rendering options with custom page size (e.g., 800x1000 pixels)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 1000));

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf);

            // Create EPUB renderer
            Aspose.Html.Rendering.EpubRenderer epubRenderer = new Aspose.Html.Rendering.EpubRenderer();

            // Render each EPUB into the same PDF device
            foreach (string epubPath in epubFiles)
            {
                using (FileStream epubStream = File.OpenRead(epubPath))
                {
                    epubRenderer.Render(pdfDevice, epubStream);
                }
            }

            // Dispose device to finalize PDF
            pdfDevice.Dispose();

            Console.WriteLine("EPUB files have been combined into PDF: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}