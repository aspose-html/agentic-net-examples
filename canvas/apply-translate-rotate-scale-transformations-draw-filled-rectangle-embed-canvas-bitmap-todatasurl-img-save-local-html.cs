// Apply translate, rotate, and scale transformations, draw a filled rectangle, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)400;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Fill background with white
            context.FillStyle = "white";
            context.FillRect(0, 0, 400, 300);

            // Apply transformations and draw a rectangle
            context.Save();
            context.Translate(200, 150);
            context.Rotate(System.Math.PI / 4); // 45 degrees
            context.Scale(0.5, 0.5);
            context.FillStyle = "red";
            context.FillRect(-50, -25, 100, 50);
            context.Restore();

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element with the canvas bitmap
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a local file
            document.Save("output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}