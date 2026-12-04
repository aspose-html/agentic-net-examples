// Write CSS file defining .card { box-shadow: 0 2px 5px rgba(0,0,0,0.3); }, link, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // CSS content
            string cssContent = ".card { box-shadow: 0 2px 5px rgba(0,0,0,0.3); }";

            // Path to save the CSS file
            string cssPath = "card.css";

            // Create a minimal HTML document (required for Aspose.Html API usage)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("<!DOCTYPE html><html><head></head><body></body></html>", "about:blank");

            // Create a <style> element and set its text to the CSS rule
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            styleElement.TextContent = cssContent;

            // Append the style element to the document head
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(styleElement);

            // Save the CSS content to a file
            System.IO.File.WriteAllText(cssPath, cssContent);

            Console.WriteLine($"CSS file saved to: {cssPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}