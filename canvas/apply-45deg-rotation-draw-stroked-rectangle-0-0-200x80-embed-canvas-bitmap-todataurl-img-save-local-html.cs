// Apply a rotation of 45 degrees, draw a stroked rectangle at (0,0) size 200x80, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Output HTML file path
            string outputPath = "output.html";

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

            // Draw rotated stroked rectangle
            context.Save();
            context.Translate(200, 100); // move to canvas center
            context.Rotate(System.Math.PI / 4); // 45 degrees
            context.StrokeStyle = "black";
            context.LineWidth = 2;
            context.StrokeRect(-100, -40, 200, 80); // rectangle centered at origin
            context.Restore();

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL("image/png");

            // Create an img element and embed the data URL
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a file
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}