// Load HTML, add internal CSS setting footer background and text color, then save document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a footer element
            string htmlContent = "<!DOCTYPE html><html><head></head><body><footer>Footer text</footer></body></html>";

            // Load HTML from the string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <style> element with CSS for the footer
            var styleElement = document.CreateElement("style");
            styleElement.TextContent = "footer { background-color: #333; color: #fff; }";

            // Append the style element to the <head> section
            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                var head = (Aspose.Html.Dom.Element)headCollection[0];
                head.AppendChild(styleElement);
            }

            // Save the modified document to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}