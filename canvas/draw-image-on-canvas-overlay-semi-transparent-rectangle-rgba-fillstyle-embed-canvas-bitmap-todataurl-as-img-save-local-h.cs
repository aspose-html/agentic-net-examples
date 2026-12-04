// Draw an image onto the canvas, then overlay a semi-transparent rectangle using rgba FillStyle, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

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
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Create an image element with a tiny red pixel PNG data URL
            string tinyPngDataUrl = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/5+BFwAE/wJ/lKXcAAAAAElFTkSuQmCC";
            Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            img.SetAttribute("src", tinyPngDataUrl);

            // Draw the image onto the canvas
            context.DrawImage(img, 0, 0);

            // Overlay a semi‑transparent rectangle using RGBA fill style
            context.FillStyle = "rgba(0, 0, 255, 0.5)";
            context.FillRect(100, 50, 300, 150);

            // Export the canvas content as a data URL and embed it as an <img>
            string canvasDataUrl = canvas.ToDataURL();
            Aspose.Html.HTMLImageElement resultImg = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            resultImg.SetAttribute("src", canvasDataUrl);
            document.Body.AppendChild(resultImg);

            // Save the HTML document to a local file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("HTML file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}