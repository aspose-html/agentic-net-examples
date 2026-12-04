// Load HTML, create a canvas element, set width and height attributes, append to body, and save.

using System;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLElement)document.CreateElement("canvas");
            canvas.SetAttribute("width", "300");
            canvas.SetAttribute("height", "150");

            // Append canvas to the body
            document.Body.AppendChild(canvas);

            // Save the modified document
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save("output.html", options);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}