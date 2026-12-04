// Load a local HTML document, select the first heading with QuerySelector('h1'), replace its content using CreateTextNode and ReplaceChild, and export the updated heading HTML.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Original Heading</h1><p>Sample paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the first <h1> element
            Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)document.QuerySelector("h1");
            if (heading == null)
            {
                Console.WriteLine("No <h1> element found in the document.");
                return;
            }

            // Create a new text node with the replacement content
            Aspose.Html.Dom.Text newTextNode = document.CreateTextNode("Updated Heading");

            // Replace the existing text node with the new one
            Aspose.Html.Dom.Node oldTextNode = heading.FirstChild;
            if (oldTextNode != null)
            {
                heading.ReplaceChild(newTextNode, oldTextNode);
            }
            else
            {
                // If there is no existing child, simply append the new text node
                heading.AppendChild(newTextNode);
            }

            // Export the updated heading HTML
            string updatedHeadingHtml = heading.OuterHTML;
            Console.WriteLine("Updated <h1> HTML:");
            Console.WriteLine(updatedHeadingHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}