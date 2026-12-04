// Create a gradient with three color stops, assign it to FillStyle, fill a complex path, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;
using System.IO;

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
            canvas.Height = (ulong)200;
            canvas.Style.Border = "1px solid #000";

            // Append canvas to the document body
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Create a linear gradient with three color stops
            Aspose.Html.Dom.Canvas.ICanvasGradient gradient = context.CreateLinearGradient(0, 0, (int)canvas.Width, 0);
            gradient.AddColorStop(0.0, "red");
            gradient.AddColorStop(0.5, "green");
            gradient.AddColorStop(1.0, "blue");

            // Assign gradient to fill style
            context.FillStyle = gradient;

            // Draw a complex path and fill it with the gradient
            context.BeginPath();
            context.MoveTo(50, 50);
            context.LineTo(450, 50);
            context.LineTo(250, 150);
            context.ClosePath();
            context.Fill();

            // Get canvas bitmap as Data URL
            string dataUrl = canvas.ToDataURL();

            // Create an img element and embed the Data URL
            Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            img.SetAttribute("alt", "Canvas Image");
            document.Body.AppendChild(img);

            // Save the HTML document to a local file
            document.Save(outputPath);
            Console.WriteLine("HTML file saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}