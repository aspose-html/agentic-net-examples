// Combine FillText and StrokeText on the same string with different styles, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML with a canvas element
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body><canvas id=\"myCanvas\" width=\"400\" height=\"200\"></canvas></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get the canvas element
            Aspose.Html.Collections.HTMLCollection canvases = document.GetElementsByTagName("canvas");
            if (canvases.Length == 0)
                throw new Exception("Canvas element not found.");

            var canvas = (Aspose.Html.HTMLCanvasElement)canvases[0];

            // Get 2D rendering context
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            // Set font
            context.Font = "30px Arial";

            // Fill text
            context.FillStyle = "#FF0000";
            context.FillText("Hello, Aspose!", 50, 100);

            // Stroke text
            context.StrokeStyle = "#0000FF";
            context.LineWidth = 2;
            context.StrokeText("Hello, Aspose!", 50, 100);

            // Convert canvas to data URL
            string dataUrl = canvas.ToDataURL();

            // Create img element and set src to data URL
            var imgElement = (Aspose.Html.HTMLElement)document.CreateElement("img");
            imgElement.SetAttribute("src", dataUrl);
            imgElement.SetAttribute("alt", "Canvas Image");

            // Append img to body
            var body = document.Body;
            body.AppendChild(imgElement);

            // Save the modified HTML to a local file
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