// Insert a horizontal rule before each code block to visually separate code from surrounding text.

using System;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Inline HTML content
                string htmlContent = "<!DOCTYPE html><html><head></head><body><h1>Hello World</h1></body></html>";

                // Create HTMLDocument from content (two‑argument constructor)
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

                // Create a <style> element and set its CSS
                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = "h1 { color: red; }";

                // Retrieve the <head> element
                Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

                // Append the style element to the head
                head.AppendChild(style);

                // Save the modified document
                string outputPath = "output.html";
                document.Save(outputPath);

                Console.WriteLine($"HTML document saved to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}