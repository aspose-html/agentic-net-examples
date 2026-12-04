// Use ICanvasRenderingContext2D to draw a bezier curve, then save the drawing as a high‑resolution JPEG.

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)800;
            canvas.Height = (ulong)600;
            document.Body.AppendChild(canvas);
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "white";
            context.FillRect(0, 0, 800, 600);
            context.BeginPath();
            context.MoveTo(100, 500);
            context.BezierCurveTo(200, 100, 600, 100, 700, 500);
            context.StrokeStyle = "blue";
            context.LineWidth = 5;
            context.Stroke();
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            System.String outputPath = "bezier.jpg";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine($"Image saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}