// Create a CSS -aspose- rule that adds a drop shadow to all canvas elements in PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.pdf";

            var document = new Aspose.Html.HTMLDocument();

            var styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.InnerHTML = "canvas { filter: drop-shadow(5px 5px 5px rgba(0,0,0,0.5)); }";
            document.Body.AppendChild(styleElement);

            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)200;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "lightblue";
            context.FillRect(0, 0, 200, 200);

            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            System.Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}