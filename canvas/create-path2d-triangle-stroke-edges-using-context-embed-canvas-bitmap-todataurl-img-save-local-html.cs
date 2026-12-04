// Create a Path2D triangle, stroke its edges using the context, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Define a triangle using Path2D
            Aspose.Html.Dom.Canvas.Path2D trianglePath = new Aspose.Html.Dom.Canvas.Path2D();
            trianglePath.MoveTo(100, 50);
            trianglePath.LineTo(400, 50);
            trianglePath.LineTo(250, 300);
            trianglePath.ClosePath();

            // Stroke the triangle
            context.StrokeStyle = "blue";
            context.LineWidth = 3;
            context.Stroke(trianglePath);

            // Convert canvas to data URL and embed as an image
            string dataUrl = canvas.ToDataURL();
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            img.SetAttribute("alt", "Canvas Image");
            document.Body.AppendChild(img);

            // Save the HTML to a local file
            string outputPath = "triangle.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}