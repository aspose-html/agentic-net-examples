// Iterate over a list of Markdown sources, add a watermark canvas overlay, and output PDFs.

using System;
using System.IO;
using Aspose.Html.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // List of markdown source files
            string[] inputs = new string[]
            {
                "sample1.md",
                "sample2.md"
            };

            for (int i = 0; i < inputs.Length; i++)
            {
                string sourcePath = inputs[i];

                // Create a minimal markdown file if it does not exist
                if (!File.Exists(sourcePath))
                {
                    File.WriteAllText(sourcePath, "# Sample Document\n\nThis is a sample markdown file.");
                }

                // Convert markdown to HTMLDocument
                using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
                {
                    // Add watermark canvas overlay
                    Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
                    canvas.Width = (ulong)600;
                    canvas.Height = (ulong)800;
                    document.Body.AppendChild(canvas);

                    Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context =
                        (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
                    context.FillStyle = "rgba(255,0,0,0.1)";
                    context.FillRect(0, 0, 600, 800);

                    // Set PDF save options
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;
                    options.BackgroundColor = System.Drawing.Color.White;
                    options.JpegQuality = 90;

                    // Output PDF path
                    string outputPath = Path.Combine(outputDir, $"output_{i}.pdf");

                    // Convert HTMLDocument to PDF
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}