// Create an HTMLDocument, add a canvas element with width 500 and height 400, and save as basic_canvas.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument();
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)400;
            document.Body.AppendChild(canvas);
            document.Save("basic_canvas.html");
            Console.WriteLine("Canvas HTML saved to basic_canvas.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}