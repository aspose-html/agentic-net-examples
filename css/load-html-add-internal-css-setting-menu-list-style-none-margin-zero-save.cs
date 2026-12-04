// Load HTML, add internal CSS setting menu list style none and margin zero, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <style> element with the desired CSS
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "ul, li { list-style: none; margin: 0; }";

            // Append the style element to the <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}