// Add a style element defining .hidden { visibility: hidden; }, append to head, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            // Load HTML from string with a base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get or create <head> element
            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                var newHead = document.CreateElement("head") as Aspose.Html.HTMLElement;
                document.DocumentElement.InsertBefore(newHead, document.Body);
                head = newHead;
            }

            // Create <style> element with CSS rule
            var styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            var css = ".hidden { visibility: hidden; }";
            var textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}