// Batch process HTML files, converting each to PDF with a watermark added via drawing API.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "PdfOutputs");
            Directory.CreateDirectory(outputDir);

            // Sample input HTML files (created if not exist)
            string[] inputs = new string[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "sample1.html"),
                Path.Combine(Directory.GetCurrentDirectory(), "sample2.html")
            };

            // Create minimal sample HTML files if they don't exist
            if (!File.Exists(inputs[0]))
            {
                File.WriteAllText(inputs[0], "<html><body><h1>Sample 1</h1><p>First document.</p></body></html>");
            }
            if (!File.Exists(inputs[1]))
            {
                File.WriteAllText(inputs[1], "<html><body><h1>Sample 2</h1><p>Second document.</p></body></html>");
            }

            for (int i = 0; i < inputs.Length; i++)
            {
                // Load HTML document from file
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputs[i], "about:blank"))
                {
                    // Create a canvas element for watermark
                    Aspose.Html.Dom.Element canvasElement = document.CreateElement("canvas");
                    Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)canvasElement;
                    canvas.Width = (ulong)800;
                    canvas.Height = (ulong)600;

                    // Get 2D rendering context
                    Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D ctx =
                        (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

                    // Draw semi‑transparent watermark text
                    ctx.Font = "30px Arial";
                    ctx.FillStyle = "rgba(255,0,0,0.3)";
                    ctx.FillText("Watermark", 50, 50);

                    // Append canvas to the document body
                    document.Body.AppendChild(canvas);

                    // Prepare PDF save options
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                    // Define output PDF path
                    string outputPath = Path.Combine(outputDir, $"output_{i + 1}.pdf");

                    // Convert HTML (with watermark) to PDF
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}