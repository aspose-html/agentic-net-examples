// Create a gradient, assign it to StrokeStyle, stroke a complex path, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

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
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)200;
            canvas.Style.Border = "1px solid #000";
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Create a linear gradient
            var gradient = context.CreateLinearGradient(0, 0, (double)canvas.Width, 0);
            gradient.AddColorStop(0, "red");
            gradient.AddColorStop(0.5, "green");
            gradient.AddColorStop(1, "blue");

            // Assign gradient to stroke style
            context.StrokeStyle = gradient;
            context.LineWidth = 4;

            // Draw a complex path
            context.BeginPath();
            context.MoveTo(50, 150);
            context.LineTo(150, 50);
            context.BezierCurveTo(200, 0, 250, 200, 300, 100);
            context.ClosePath();
            context.Stroke();

            // Embed the canvas bitmap as an <img> using ToDataURL
            string dataUrl = canvas.ToDataURL();
            var img = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            img.Style.MarginTop = "20px";
            document.Body.AppendChild(img);

            // Save the HTML to a local file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}