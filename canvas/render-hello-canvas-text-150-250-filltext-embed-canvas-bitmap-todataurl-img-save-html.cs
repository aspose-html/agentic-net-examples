// Render text "Hello Canvas" at position (150,250) using FillText, embed the Canvas bitmap using ToDataURL as an img, and save local HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context and draw text
            var context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "black";
            context.FillText("Hello Canvas", 150, 250);

            // Convert canvas to data URL and embed as an image
            string dataUrl = canvas.ToDataURL();
            var img = (Aspose.Html.HTMLElement)document.CreateElement("img");
            img.SetAttribute("src", dataUrl);
            document.Body.AppendChild(img);

            // Save the HTML document to a file
            document.Save("output.html");
            Console.WriteLine("HTML saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}