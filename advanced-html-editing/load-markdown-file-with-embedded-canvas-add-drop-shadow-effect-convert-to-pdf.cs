// Load a Markdown file with embedded canvas, add a drop shadow effect, and convert to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom.Canvas;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output PDF paths
            string sourcePath = "sample.md";
            string savePath = "output.pdf";

            // Create a minimal markdown file with an embedded canvas element
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Document\n\n<canvas id=\"myCanvas\"></canvas>";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)200;
            canvas.Height = (ulong)100;

            // Append canvas to the document body
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Draw drop shadow (simple offset rectangle)
            context.FillStyle = "rgba(0,0,0,0.5)";
            context.FillRect(10, 10, 180, 80);

            // Draw main rectangle
            context.FillStyle = "red";
            context.FillRect(0, 0, 180, 80);

            // Set PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            options.JpegQuality = 90;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}