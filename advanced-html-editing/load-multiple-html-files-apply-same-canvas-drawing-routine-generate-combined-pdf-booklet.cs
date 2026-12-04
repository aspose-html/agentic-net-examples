// Load multiple HTML files, apply the same canvas drawing routine, and generate a combined PDF booklet.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><body><h1>Page 1</h1></body></html>";
            string html2 = "<html><body><h1>Page 2</h1></body></html>";
            string html3 = "<html><body><h1>Page 3</h1></body></html>";
            string baseUri = "about:blank";

            // Load HTML documents
            var document1 = new Aspose.Html.HTMLDocument(html1, baseUri);
            var document2 = new Aspose.Html.HTMLDocument(html2, baseUri);
            var document3 = new Aspose.Html.HTMLDocument(html3, baseUri);

            // Apply canvas drawing to each document
            ApplyCanvasDrawing(document1);
            ApplyCanvasDrawing(document2);
            ApplyCanvasDrawing(document3);

            // Render combined PDF booklet
            string outputPath = "CombinedBooklet.pdf";
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            renderer.Render(device, document1, document2, document3);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ApplyCanvasDrawing(Aspose.Html.HTMLDocument document)
    {
        // Create canvas element
        var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
        canvas.Width = (ulong)500;
        canvas.Height = (ulong)300;
        document.Body.AppendChild(canvas);

        // Get 2D rendering context
        var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

        // Create linear gradient
        var gradient = context.CreateLinearGradient(0, 0, (int)canvas.Width, 0);
        gradient.AddColorStop(0, "red");
        gradient.AddColorStop(40, "green");
        gradient.AddColorStop(90, "blue");

        // Apply gradient to fill and stroke
        context.FillStyle = gradient;
        context.StrokeStyle = gradient;

        // Draw text and rectangle
        context.FillText("Sample Text", 10, 90, 500);
        context.FillRect(0, 95, 500, 100);
    }
}