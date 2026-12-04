// Load an EPUB file, locate its canvas element, draw text, and export the page as PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Dom.Canvas;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file or create a minimal one)
            string epubPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.epub");
            // Ensure the EPUB file exists (create a placeholder if needed)
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Load the EPUB content into an HTMLDocument
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Load as generic HTML content; base URI is set to a dummy value
                HTMLDocument document = new HTMLDocument(epubStream, "about:blank");

                // Locate the first <canvas> element, or create one if none exists
                HTMLCanvasElement canvas = null;
                var canvasCollection = document.GetElementsByTagName("canvas");
                if (canvasCollection.Length > 0)
                {
                    canvas = (HTMLCanvasElement)canvasCollection[0];
                }
                else
                {
                    canvas = (HTMLCanvasElement)document.CreateElement("canvas");
                    canvas.Width = (ulong)300;
                    canvas.Height = (ulong)150;
                    document.Body.AppendChild(canvas);
                }

                // Obtain 2D rendering context
                ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");

                // Simple drawing: fill background and write text
                context.FillStyle = "lightgray";
                context.FillRect(0, 0, (double)canvas.Width, (double)canvas.Height);
                context.FillStyle = "black";
                context.Font = "20px Arial";
                context.FillText("Hello from EPUB canvas!", 10, 50);
                
                // Export the modified page to PDF
                string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
                PdfDevice pdfDevice = new PdfDevice(outputPdf);
                HtmlRenderer renderer = new HtmlRenderer();
                renderer.Render(pdfDevice, document);
            }

            Console.WriteLine("EPUB processed and PDF saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}