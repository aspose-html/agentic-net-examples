// Apply background-color to all div elements with class “content” using internal CSS.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with divs having class "content"
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div class=\"content\">Hello</div><div class=\"content\">World</div></body></html>";

            // Load the HTML from a string (inline content)
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Ensure a <head> element exists
            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create a <style> element with the desired CSS rule
            var styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            styleElement.TextContent = ".content { background-color: #FFCC00; }";

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}