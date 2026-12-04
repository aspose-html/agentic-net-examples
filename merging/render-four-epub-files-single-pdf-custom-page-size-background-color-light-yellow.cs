// Render four EPUB files into a single PDF, applying custom page size and setting PdfRenderingOptions.BackgroundColor to light yellow.

using System;
using System.IO;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB files (replace with actual paths if needed)
            string[] epubFiles = new string[]
            {
                Path.Combine("Input", "book1.epub"),
                Path.Combine("Input", "book2.epub"),
                Path.Combine("Input", "book3.epub"),
                Path.Combine("Input", "book4.epub")
            };

            // Ensure input directory exists (create minimal sample files if missing)
            string inputDir = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            if (!Directory.Exists(inputDir))
                Directory.CreateDirectory(inputDir);
            foreach (var path in epubFiles)
            {
                if (!File.Exists(path))
                {
                    // Create an empty placeholder file; real EPUB content is required for actual rendering
                    File.WriteAllBytes(path, new byte[0]);
                }
            }

            // Output PDF path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);
            string outputPdf = Path.Combine(outputDir, "Combined.pdf");

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            // Custom page size (e.g., 800x1000 pixels)
            pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 1000));
            // Light yellow background
            pdfOptions.BackgroundColor = System.Drawing.Color.LightYellow;

            // Create PDF device
            using (Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf))
            {
                // Create HTML renderer
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

                // Render each EPUB into the same PDF device
                foreach (string epubPath in epubFiles)
                {
                    // Load EPUB as HTMLDocument (Aspose.Html can handle EPUB as a container)
                    using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(epubPath))
                    {
                        renderer.Render(pdfDevice, doc);
                    }
                }
            }

            Console.WriteLine("EPUB files have been rendered into a single PDF: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}