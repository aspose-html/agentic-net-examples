// Load an HTML file with HTMLDocument(string), modify a div's inner text, and save as modified.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "modified.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myDiv\">Original content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the <div> element with id="myDiv" and modify its inner text
            HTMLCollection divElements = document.GetElementsByTagName("div");
            foreach (Element element in divElements)
            {
                if (element.GetAttribute("id") == "myDiv")
                {
                    HTMLElement div = (HTMLElement)element;
                    div.InnerHTML = "Modified content";
                    break;
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}