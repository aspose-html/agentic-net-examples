// Use BeginPath to draw a custom star shape, stroke its outline, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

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
            int canvasWidth = 300;
            int canvasHeight = 300;
            canvas.Width = (ulong)canvasWidth;
            canvas.Height = (ulong)canvasHeight;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Fill background
            context.FillStyle = "white";
            context.FillRect(0, 0, canvasWidth, canvasHeight);

            // Draw a 5-point star
            double centerX = canvasWidth / 2.0;
            double centerY = canvasHeight / 2.0;
            double outerRadius = 100;
            double innerRadius = 40;
            int points = 5;
            double angleStep = Math.PI / points;

            context.BeginPath();
            for (int i = 0; i < points * 2; i++)
            {
                double radius = (i % 2 == 0) ? outerRadius : innerRadius;
                double angle = i * angleStep - Math.PI / 2;
                double x = centerX + radius * Math.Cos(angle);
                double y = centerY + radius * Math.Sin(angle);
                if (i == 0)
                    context.MoveTo(x, y);
                else
                    context.LineTo(x, y);
            }
            context.ClosePath();
            context.StrokeStyle = "black";
            context.LineWidth = 2;
            context.Stroke();

            // Convert canvas to data URL and embed as an image
            string dataUrl = canvas.ToDataURL();
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML to a local file
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}