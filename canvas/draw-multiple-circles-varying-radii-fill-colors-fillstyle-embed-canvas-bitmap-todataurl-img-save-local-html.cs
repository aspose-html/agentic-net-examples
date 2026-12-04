// Draw multiple circles with varying radii and fill colors using FillStyle, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

public class Program
{
    public static void Main()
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
            canvas.Height = (ulong)400;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Fill background
            context.FillStyle = "white";
            context.FillRect(0, 0, 400, 400);

            // Define colors for circles
            string[] colors = new string[] { "#FF0000", "#00FF00", "#0000FF", "#FFFF00", "#FF00FF", "#00FFFF" };
            int centerX = 200;
            int centerY = 200;

            // Draw circles with varying radii and fill colors
            for (int i = 0; i < colors.Length; i++)
            {
                int radius = 20 + i * 30;
                context.BeginPath();
                context.Arc(centerX, centerY, radius, 0, 2 * System.Math.PI, false);
                context.FillStyle = colors[i];
                context.Fill();
            }

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL("image/png");

            // Create an img element and embed the data URL
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a file
            document.Save(outputPath);
            System.Console.WriteLine("HTML file saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}