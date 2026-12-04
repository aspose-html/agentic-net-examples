// Draw text with FillText, rotate the context, then draw another text with StrokeText, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)400;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Fill background
            context.FillStyle = "white";
            context.FillRect(0, 0, 400, 200);

            // Draw rotated filled text
            context.Save();
            context.Translate(200, 100);
            context.Rotate(System.Math.PI / 4);
            context.FillStyle = "black";
            context.Font = "20px Arial";
            context.FillText("Rotated Text", 0, 0);
            context.Restore();

            // Draw stroked text
            context.StrokeStyle = "red";
            context.Font = "20px Arial";
            context.StrokeText("Stroked Text", 10, 150);

            // Convert canvas to data URL and embed as an image
            string dataUrl = canvas.ToDataURL();
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a file
            document.Save("output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}