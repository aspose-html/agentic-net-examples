// Merge several EPUB files into one PDF, applying custom page size and a rendering timeout of 15 seconds.

using System;
using System.IO;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file paths (replace with actual paths or create sample files)
            string[] epubPaths = new string[]
            {
                Path.Combine(Environment.CurrentDirectory, "sample1.epub"),
                Path.Combine(Environment.CurrentDirectory, "sample2.epub")
            };

            // Ensure sample EPUB files exist (create empty placeholder files for the example)
            foreach (var path in epubPaths)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllBytes(path, new byte[0]);
                }
            }

            // Load each EPUB as an HTMLDocument (using stream constructor)
            var documents = new Aspose.Html.HTMLDocument[epubPaths.Length];
            for (int i = 0; i < epubPaths.Length; i++)
            {
                using (FileStream stream = File.OpenRead(epubPaths[i]))
                {
                    // Load EPUB content; base URI is set to a dummy value
                    documents[i] = new Aspose.Html.HTMLDocument(stream, "about:blank");
                }
            }

            // Configure PDF rendering options with custom page size
            PdfRenderingOptions pdfOptions = new PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Page(new Size(
                Length.FromPixels(800),   // width in pixels
                Length.FromPixels(1200)   // height in pixels
            ));

            // Output PDF path
            string outputPdfPath = Path.Combine(Environment.CurrentDirectory, "merged_output.pdf");

            // Create PDF device
            PdfDevice pdfDevice = new PdfDevice(pdfOptions, outputPdfPath);

            // Create HTML renderer
            HtmlRenderer renderer = new HtmlRenderer();

            // Render all documents into a single PDF with a 15‑second timeout
            TimeSpan timeout = TimeSpan.FromSeconds(15);
            renderer.Render(pdfDevice, timeout, documents);

            Console.WriteLine($"Merged PDF created at: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}