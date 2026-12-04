// Load a local HTML document, create a text node with multiline content, append it to a pre element, and export the pre element's text.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML file
            string inputPath = "input.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <pre> element
            Aspose.Html.HTMLElement preElement = (Aspose.Html.HTMLElement)document.CreateElement("pre");

            // Create a multiline text node
            string multilineText = "Line 1\nLine 2\nLine 3";
            Aspose.Html.Dom.Text textNode = document.CreateTextNode(multilineText);

            // Append the text node to the <pre> element
            preElement.AppendChild(textNode);

            // Append the <pre> element to the document body
            document.Body.AppendChild(preElement);

            // Export the text content of the <pre> element
            string exportedText = preElement.TextContent;
            Console.WriteLine("Exported text from <pre> element:");
            Console.WriteLine(exportedText);

            // Optionally save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}