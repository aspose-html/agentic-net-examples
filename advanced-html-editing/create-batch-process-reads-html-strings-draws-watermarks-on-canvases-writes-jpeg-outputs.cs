// Create a batch process that reads HTML strings, draws watermarks on canvases, and writes JPEG outputs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            string[] inputs = new string[]
            {
                "<html><body><h1>First Document</h1></body></html>",
                "<html><body><h1>Second Document</h1></body></html>"
            };

            for (int i = 0; i < inputs.Length; i++)
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputs[i], "about:blank"))
                {
                    // Create canvas element
                    var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
                    canvas.Width = (ulong)400;
                    canvas.Height = (ulong)200;

                    // Get 2D rendering context
                    var ctx = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

                    // Draw watermark
                    ctx.FillStyle = "rgba(255,0,0,0.5)";
                    ctx.Font = "30px Arial";
                    ctx.FillText("Watermark", 20, 100);

                    // Append canvas to body
                    document.Body.AppendChild(canvas);

                    // Convert to JPEG
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    string outputPath = Path.Combine(outputDir, $"output_{i}.jpg");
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