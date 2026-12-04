// Create a canvas, draw overlapping filled and stroked rectangles with different FillStyle and StrokeStyle colors, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Create an HTML document with a basic structure
            var document = new Aspose.Html.HTMLDocument(
                "<!DOCTYPE html><html><head><meta charset='utf-8'></head><body></body></html>",
                "about:blank");

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Draw first filled rectangle
            context.FillStyle = "rgba(255,0,0,0.5)"; // semi‑transparent red
            context.FillRect(20, 20, 100, 80);

            // Draw second overlapping filled rectangle
            context.FillStyle = "rgba(0,0,255,0.5)"; // semi‑transparent blue
            context.FillRect(60, 60, 120, 80);

            // Convert canvas content to a data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element that uses the data URL
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the resulting HTML to a local file
            string outputPath = Path.Combine(Environment.CurrentDirectory, "canvas_example.html");
            document.Save(outputPath);
            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}