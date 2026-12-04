// Merge multiple EPUB files into one PDF while using PdfRenderingOptions.PageSetup.AnyPage to define custom page size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB files
            string[] epubFiles = new string[] { "book1.epub", "book2.epub" };
            // Output PDF file
            string outputPdf = "merged.pdf";

            // Create minimal sample EPUB files if they do not exist
            foreach (string path in epubFiles)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllBytes(path, new byte[0]);
                }
            }

            // Configure PDF rendering options with custom page size (e.g., A4)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));

            // Create PDF device for output
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdf))
            {
                // Renderer for EPUB files
                Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer();

                // Render each EPUB into the same PDF device (pages are appended)
                foreach (string epubPath in epubFiles)
                {
                    using (FileStream stream = File.OpenRead(epubPath))
                    {
                        renderer.Render(device, stream);
                    }
                }
            }

            Console.WriteLine("Merged EPUB files into PDF: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}