// Define an internal CSS rule to set the body background-color for the entire page and save.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <body> element and remove any existing background-color style
            var body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            body.Style.RemoveProperty("background-color");

            // Create a <style> element with the internal CSS rule
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "body { background-color: rgb(229, 243, 253) }";

            // Append the <style> element to the <head>
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}