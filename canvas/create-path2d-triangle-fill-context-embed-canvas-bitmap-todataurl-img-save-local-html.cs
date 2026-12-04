// Create a Path2D triangle, fill it using the context, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element and set its size
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)150;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context =
                (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Define a red fill style
            context.FillStyle = "#FF0000";

            // Create a Path2D triangle
            Aspose.Html.Dom.Canvas.Path2D trianglePath = new Aspose.Html.Dom.Canvas.Path2D();
            trianglePath.MoveTo(50, 10);
            trianglePath.LineTo(150, 150);
            trianglePath.LineTo(10, 150);
            trianglePath.ClosePath();

            // Fill the triangle
            context.Fill(trianglePath);

            // Convert canvas content to data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element with the data URL as source
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a local file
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