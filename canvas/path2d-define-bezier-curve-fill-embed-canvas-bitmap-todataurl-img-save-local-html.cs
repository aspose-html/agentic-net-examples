// Use Path2D to define a bezier curve, fill it, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define output HTML file path
            string outputPath = "output.html";

            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Define a bezier curve using Path2D
            Aspose.Html.Dom.Canvas.Path2D path = new Aspose.Html.Dom.Canvas.Path2D();
            path.MoveTo(50, 250);
            path.BezierCurveTo(150, 50, 350, 450, 450, 250);

            // Fill the path with red color
            context.FillStyle = "#FF0000";
            context.Fill(path);

            // Convert canvas content to Data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element and embed the Data URL
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            img.SetAttribute("alt", "Canvas Image");
            document.Body.AppendChild(img);

            // Save the HTML document to a file
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}