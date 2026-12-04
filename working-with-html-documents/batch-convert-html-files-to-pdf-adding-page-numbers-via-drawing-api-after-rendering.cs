// Batch convert HTML files to PDF, adding page numbers via drawing API after rendering.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;
using Aspose.Html.Dom.Canvas;

class Program
{
    static void Main()
    {
        try
        {
            // Input folder containing HTML files
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "HTMLInputs");
            // Ensure the folder exists
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            // Create sample HTML files if none exist
            string[] sampleFiles = new string[]
            {
                Path.Combine(inputFolder, "sample1.html"),
                Path.Combine(inputFolder, "sample2.html")
            };
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                File.WriteAllText(sampleFiles[0], "<html><body><h1>Sample 1</h1><p>First document.</p></body></html>");
                File.WriteAllText(sampleFiles[1], "<html><body><h1>Sample 2</h1><p>Second document.</p></body></html>");
            }

            // Collect HTML documents
            List<Aspose.Html.HTMLDocument> documents = new List<Aspose.Html.HTMLDocument>();
            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");
            int pageNumber = 1;
            foreach (string htmlPath in htmlFiles)
            {
                // Load HTML content
                string htmlContent = File.ReadAllText(htmlPath);
                Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

                // Create a canvas for page number overlay
                Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)doc.CreateElement("canvas");
                // Set canvas size (A4: 595x842 points)
                canvas.Width = (ulong)595;
                canvas.Height = (ulong)842;

                // Get 2D drawing context
                ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");
                // Set text style
                context.FillStyle = "black";
                // Draw page number at bottom-right corner
                string pageText = $"Page {pageNumber}";
                // Approximate position
                context.FillText(pageText, 500, 820, 0);

                // Append canvas to body
                doc.Body.AppendChild(canvas);

                documents.Add(doc);
                pageNumber++;
            }

            // PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF path
            string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "BatchOutput.pdf");

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdf);

            // Render all documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, documents.ToArray());

            Console.WriteLine($"Batch conversion completed. PDF saved to: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}