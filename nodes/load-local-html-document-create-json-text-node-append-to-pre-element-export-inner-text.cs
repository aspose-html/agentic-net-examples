// Load a local HTML document, create a text node containing JSON data, append it to a pre element, and export the pre element's inner text.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file with a <pre> element
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><pre id=\"output\"></pre></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Locate the <pre> element by its ID
            Element preElement = document.GetElementById("output");
            if (preElement == null)
            {
                Console.WriteLine("Pre element not found.");
                return;
            }

            // Create JSON data as a text node
            string jsonData = "{\"name\":\"John Doe\",\"age\":30}";
            Text textNode = document.CreateTextNode(jsonData);

            // Append the text node to the <pre> element
            preElement.AppendChild(textNode);

            // Export the inner text of the <pre> element
            string result = preElement.TextContent;
            Console.WriteLine("Extracted inner text:");
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}