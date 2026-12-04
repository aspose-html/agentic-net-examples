// Load html_create_internal_blockquote_border.html, create style element with blockquote { border-style: solid; border-color: rgb(100,150,200); }, add to head, save html_create_internal_blockquote_border.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "html_create_internal_blockquote_border.html";

            // Ensure the input file exists; create a minimal HTML file if it does not.
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body><blockquote>Sample text</blockquote></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the file.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with the desired CSS.
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            styleElement.TextContent = "blockquote { border-style: solid; border-color: rgb(100,150,200); }";

            // Get the <head> element.
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new InvalidOperationException("The document does not contain a <head> element.");
            }
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

            // Append the style element to the head.
            head.AppendChild(styleElement);

            // Save the modified document back to the same file.
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}