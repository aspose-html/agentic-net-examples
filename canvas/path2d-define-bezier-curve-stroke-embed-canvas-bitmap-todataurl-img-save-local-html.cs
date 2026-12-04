// Use Path2D to define a bezier curve, stroke it, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Fill background
            context.FillStyle = "white";
            context.FillRect(0, 0, (int)canvas.Width, (int)canvas.Height);

            // Define a bezier curve using Path2D
            Aspose.Html.Dom.Canvas.Path2D path = new Aspose.Html.Dom.Canvas.Path2D();
            path.MoveTo(50, 150);
            path.BezierCurveTo(150, 0, 350, 300, 450, 150);

            // Stroke the path
            context.StrokeStyle = "blue";
            context.LineWidth = 3;
            context.Stroke(path);

            // Convert canvas to data URL and embed as an image
            string dataUrl = canvas.ToDataURL();
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}