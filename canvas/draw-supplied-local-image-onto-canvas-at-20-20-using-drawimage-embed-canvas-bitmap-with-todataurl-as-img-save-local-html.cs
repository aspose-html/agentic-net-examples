// Draw an supplied local image onto the canvas at position (20,20) using DrawImage, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string imagePath = "sample.jpg"; // ensure this file exists in the working directory
            string htmlPath = "output.html";

            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)400;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Fill background with white
            context.FillStyle = "white";
            context.FillRect(0, 0, 400, 300);

            // Create an image element and set its source to the local image
            Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            // Convert local file path to a file URI
            img.Src = new Uri(System.IO.Path.GetFullPath(imagePath)).AbsoluteUri;

            // Draw the image onto the canvas at (20,20)
            context.DrawImage(img, 20, 20);

            // Get the canvas bitmap as a data URL
            string dataUrl = canvas.ToDataURL();

            // Create an <img> element to embed the data URL
            Aspose.Html.HTMLImageElement resultImg = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            resultImg.Src = dataUrl;
            document.Body.AppendChild(resultImg);

            // Save the HTML document to a file
            document.Save(htmlPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}