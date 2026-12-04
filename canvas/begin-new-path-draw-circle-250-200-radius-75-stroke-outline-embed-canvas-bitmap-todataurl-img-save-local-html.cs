// Begin a new path, draw a circle at (250,200) radius 75, stroke its outline, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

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
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)400;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Draw a circle at (250,200) with radius 75 and stroke its outline
            context.BeginPath();
            context.Arc(250.0, 200.0, 75.0, 0.0, System.Math.PI * 2.0, false);
            context.Stroke();

            // Convert canvas to data URL and embed as an image
            string dataUrl = canvas.ToDataURL();
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a local file
            document.Save("output.html");
            System.Console.WriteLine("HTML file saved as output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}