// Batch convert HTML to PDF, applying a header and footer on each page of the output.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputHtml");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "OutputPdf");

            // Ensure folders exist
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create sample HTML files if none exist
            string[] sampleFiles = new string[]
            {
                Path.Combine(inputFolder, "sample1.html"),
                Path.Combine(inputFolder, "sample2.html")
            };

            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string sampleContent1 = "<html><body><h1>Sample Document 1</h1><p>This is the first sample HTML file.</p></body></html>";
                string sampleContent2 = "<html><body><h1>Sample Document 2</h1><p>This is the second sample HTML file.</p></body></html>";
                File.WriteAllText(sampleFiles[0], sampleContent1);
                File.WriteAllText(sampleFiles[1], sampleContent2);
            }

            // Header and footer HTML (inline)
            string headerHtml = "<html><body><div style='font-size:12pt; text-align:center;'>Header - My Company</div></body></html>";
            string footerHtml = "<html><body><div style='font-size:10pt; text-align:center;'>Footer - Page <span class='pageNumber'></span></div></body></html>";

            // Prepare renderer (shared)
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Process each HTML file
            foreach (string inputPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

                // Load documents
                Aspose.Html.HTMLDocument headerDoc = new Aspose.Html.HTMLDocument(headerHtml, "about:blank");
                Aspose.Html.HTMLDocument bodyDoc = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.HTMLDocument footerDoc = new Aspose.Html.HTMLDocument(footerHtml, "about:blank");

                // PDF rendering options
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size (points)
                options.BackgroundColor = System.Drawing.Color.White;

                // PDF device
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

                // Render header, body, and footer into a single PDF
                renderer.Render(device, headerDoc, bodyDoc, footerDoc);

                // Cleanup
                device.Dispose();
                headerDoc.Dispose();
                bodyDoc.Dispose();
                footerDoc.Dispose();

                Console.WriteLine("Converted '{0}' to PDF with header/footer.", Path.GetFileName(inputPath));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}