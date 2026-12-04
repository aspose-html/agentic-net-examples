// Load a local HTML document, create a style element with media query rules, append to head, and write the style's CSS to a file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string inputHtmlPath = "sample.html";
            string outputCssPath = "style.css";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputHtmlPath, minimalHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Create a <style> element
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");

            // Define CSS with a media query
            string css = "@media screen and (max-width: 600px) { body { background-color: lightblue; } }";

            // Create a text node containing the CSS and append it to the style element
            Aspose.Html.Dom.Text textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);

            // Ensure the document has a <head> element
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Save the modified HTML document (optional)
            string outputHtmlPath = "modified.html";
            document.Save(outputHtmlPath);

            // Write the CSS content to a separate file
            File.WriteAllText(outputCssPath, css);

            Console.WriteLine("Style element added and CSS saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}