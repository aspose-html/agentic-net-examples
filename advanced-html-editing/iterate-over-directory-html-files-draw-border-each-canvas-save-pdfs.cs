// Iterate over a directory of HTML files, draw a border on each canvas, and save PDFs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDirectory = "InputHtml";
            string outputDirectory = "OutputPdf";

            // Ensure output directory exists
            Directory.CreateDirectory(outputDirectory);

            // Create sample input directory and file if none exist
            if (!Directory.Exists(inputDirectory) || Directory.GetFiles(inputDirectory, "*.html").Length == 0)
            {
                Directory.CreateDirectory(inputDirectory);
                string samplePath = Path.Combine(inputDirectory, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            foreach (string htmlPath in Directory.GetFiles(inputDirectory, "*.html"))
            {
                // Load HTML document from file
                var document = new Aspose.Html.HTMLDocument(htmlPath);

                // Create a canvas element
                var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
                canvas.Width = (ulong)800;
                canvas.Height = (ulong)600;
                document.Body.AppendChild(canvas);

                // Get 2D rendering context
                var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

                // Draw a black border (5px thick) around the canvas
                int border = 5;
                int w = 800;
                int h = 600;
                context.FillStyle = "black";
                context.FillRect(0, 0, w, border);                     // Top
                context.FillRect(0, h - border, w, border);           // Bottom
                context.FillRect(0, 0, border, h);                    // Left
                context.FillRect(w - border, 0, border, h);           // Right

                // Prepare PDF output path
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(htmlPath);
                string pdfPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");

                // Render to PDF
                var device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath);
                document.RenderTo(device);
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}