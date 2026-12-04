// Use BeginPath to draw a custom star shape with lines, fill it, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Canvas;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            HTMLDocument document = new HTMLDocument();

            // Create a canvas element
            HTMLCanvasElement canvas = (HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Draw a star shape
            double cx = 150;
            double cy = 150;
            double outerRadius = 100;
            double innerRadius = 40;
            int points = 5;
            double angle = -Math.PI / 2;

            context.BeginPath();
            for (int i = 0; i < points * 2; i++)
            {
                double r = (i % 2 == 0) ? outerRadius : innerRadius;
                double x = cx + r * Math.Cos(angle);
                double y = cy + r * Math.Sin(angle);
                if (i == 0)
                    context.MoveTo(x, y);
                else
                    context.LineTo(x, y);
                angle += Math.PI / points;
            }
            context.ClosePath();
            context.Fill();

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element with the data URL
            HTMLElement img = (HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a file
            document.Save("star.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}