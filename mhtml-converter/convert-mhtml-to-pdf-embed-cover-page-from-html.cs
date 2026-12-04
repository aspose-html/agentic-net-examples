// Write code to convert MHTML to PDF and then embed a cover page generated from a separate HTML file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string coverHtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "cover.html");
            string mhtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.mhtml");
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "result.pdf");

            // Create a minimal cover HTML file if it does not exist
            if (!File.Exists(coverHtmlPath))
            {
                string coverHtmlContent = "<!DOCTYPE html><html><head><title>Cover</title></head><body><h1>Cover Page</h1></body></html>";
                File.WriteAllText(coverHtmlPath, coverHtmlContent);
            }

            // Create a minimal MHTML file if it does not exist (simple HTML saved with .mhtml extension)
            if (!File.Exists(mhtmlPath))
            {
                string mhtmlContent = "<!DOCTYPE html><html><head><title>MHTML</title></head><body><h2>MHTML Content</h2></body></html>";
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            // Load the cover page and the MHTML content as HTML documents
            var coverDocument = new Aspose.Html.HTMLDocument(coverHtmlPath);
            var mhtmlDocument = new Aspose.Html.HTMLDocument(mhtmlPath);

            // Prepare PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Render both documents into a single PDF (cover page first)
            using (var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdfPath))
            {
                var renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(pdfDevice, coverDocument);
                renderer.Render(pdfDevice, mhtmlDocument);
            }

            Console.WriteLine($"PDF created successfully at: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}