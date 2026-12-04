// Set StrokeStyle to a gradient from (0,0) to (0,500) with three stops, stroke a rectangle, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Canvas;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a new empty HTML document
            HTMLDocument document = new HTMLDocument();

            // Create a canvas element
            HTMLCanvasElement canvas = (HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Create a vertical linear gradient from (0,0) to (0,500)
            ICanvasGradient gradient = context.CreateLinearGradient(0, 0, 0, 500);
            gradient.AddColorStop(0, "red");
            gradient.AddColorStop(0.5, "green");
            gradient.AddColorStop(1, "blue");

            // Set stroke style to the gradient and stroke a rectangle covering the canvas
            context.StrokeStyle = gradient;
            context.StrokeRect(0, 0, (double)canvas.Width, (double)canvas.Height);

            // Convert canvas content to data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element with the data URL as source
            HTMLElement img = (HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a local file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            Console.WriteLine("HTML file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}