// Render text "Outline Text" at position (100,100) using StrokeText, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;
using Aspose.Html;
using Aspose.Html.Dom.Canvas;
using Aspose.Html;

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
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Optional: set font and style
            context.Font = "30px Arial";
            context.StrokeStyle = "blue";
            context.LineWidth = 2;

            // Draw outlined text at (100,100)
            context.StrokeText("Outline Text", 100, 100);

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element and embed the data URL
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML to a local file
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}