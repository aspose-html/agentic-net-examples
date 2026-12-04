// Apply a scaling factor of 1.5, draw a filled circle at (100,100) radius 40, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom.Canvas;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Apply scaling factor of 1.5
            context.Scale(1.5, 1.5);

            // Draw a filled circle at (100,100) with radius 40
            context.BeginPath();
            context.Arc(100, 100, 40, 0, 2 * System.Math.PI, false);
            context.FillStyle = "#FF0000";
            context.Fill();

            // Convert canvas to data URL and embed as an <img>
            string dataUrl = canvas.ToDataURL();
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML to a local file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}