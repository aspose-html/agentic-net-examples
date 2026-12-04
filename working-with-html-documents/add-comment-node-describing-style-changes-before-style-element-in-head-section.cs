// Add a comment node describing style changes before the style element in the head section.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";
            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get or create <head> element
            Aspose.Html.HTMLElement head = null;
            var heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                head = (Aspose.Html.HTMLElement)heads[0];
            }
            else
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create <style> element with CSS
            var style = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            var cssNode = document.CreateTextNode("body { background-color: rgb(229, 243, 253); }");
            style.AppendChild(cssNode);

            // Append style to head
            head.AppendChild(style);

            // Add comment node describing style changes before the style element
            var comment = document.CreateComment("Style changes: set background color");
            head.InsertBefore(comment, style);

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