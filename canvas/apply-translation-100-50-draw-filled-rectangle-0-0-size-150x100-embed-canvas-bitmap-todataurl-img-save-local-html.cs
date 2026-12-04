// Apply a translation of (100,50), draw a filled rectangle at (0,0) size 150x100, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Apply translation
            context.Translate(100, 50);

            // Draw filled rectangle
            context.FillStyle = "white";
            context.FillRect(0, 0, 150, 100);

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element with the canvas bitmap
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML to a local file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}