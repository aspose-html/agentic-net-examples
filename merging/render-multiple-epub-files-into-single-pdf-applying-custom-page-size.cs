// Render multiple EPUB files into a single PDF using EpubRenderer and PdfDevice, applying custom page size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Output PDF file
            string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "Combined.pdf");

            // PDF rendering options with custom page size (e.g., 800x1000 pixels)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 1000));

            // PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf);

            // EPUB renderer
            Aspose.Html.Rendering.EpubRenderer epubRenderer = new Aspose.Html.Rendering.EpubRenderer();

            // EPUB files to combine
            string[] epubFiles = new string[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "book1.epub"),
                Path.Combine(Directory.GetCurrentDirectory(), "book2.epub")
            };

            foreach (string epubPath in epubFiles)
            {
                using (FileStream epubStream = File.OpenRead(epubPath))
                {
                    // Render each EPUB into the same PDF device
                    epubRenderer.Render(pdfDevice, epubStream);
                }
            }

            Console.WriteLine($"Combined PDF saved to: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}