// Draw a rectangle, then use DrawImage to place an image inside its bounds, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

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
            canvas.Width = (ulong)200;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Draw a rectangle (filled)
            context.FillStyle = "lightgray";
            context.FillRect(0, 0, 200, 200);

            // Create an image element with a small red dot (data URL)
            Aspose.Html.HTMLImageElement sourceImg = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            sourceImg.Src = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";
            sourceImg.Width = 100;
            sourceImg.Height = 100;

            // Draw the image inside the rectangle
            context.DrawImage(sourceImg, 50, 50, 100, 100);

            // Get canvas bitmap as data URL
            string canvasDataUrl = canvas.ToDataURL();

            // Embed the canvas bitmap into the HTML as an <img>
            Aspose.Html.HTMLImageElement embedImg = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            embedImg.Src = canvasDataUrl;
            embedImg.Alt = "Canvas Snapshot";
            embedImg.Width = 200;
            embedImg.Height = 200;
            document.Body.AppendChild(embedImg);

            // Save the HTML document to a local file
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}