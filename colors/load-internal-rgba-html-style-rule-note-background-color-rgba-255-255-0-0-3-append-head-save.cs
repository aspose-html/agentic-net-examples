// Load internal_rgba.html, create style rule for .note { background-color: rgba(255,255,0,0.3); }, append to head, save internal_rgba.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "internal_rgba.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><div class=\"note\">Sample note</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <head> element
            HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new InvalidOperationException("The document does not contain a <head> element.");
            }
            Element head = (Element)headCollection[0];

            // Create a <style> element with the desired CSS rule
            Element style = document.CreateElement("style");
            style.TextContent = ".note { background-color: rgba(255,255,0,0.3); }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}