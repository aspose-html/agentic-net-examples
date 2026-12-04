// Add a canvas element with fixed dimensions to an empty HTMLDocument and save as canvas.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");

            // Set fixed dimensions (example: 300x150)
            canvas.Width = (ulong)300;
            canvas.Height = (ulong)150;

            // Append the canvas to the document body
            document.Body.AppendChild(canvas);

            // Save the document to a file
            document.Save("canvas.html");
            Console.WriteLine("Canvas HTML saved to canvas.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}