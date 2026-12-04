// Retrieve last child of a list using LastChild, remove it, and save the updated HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li><li>Item 3</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all <ul> elements
            HTMLCollection lists = document.GetElementsByTagName("ul");

            // If there is at least one list, remove its last child
            if (lists.Length > 0)
            {
                HTMLElement list = (HTMLElement)lists[0];
                Node lastChild = list.LastChild;
                if (lastChild != null && lastChild.ParentNode != null)
                {
                    lastChild.ParentNode.RemoveChild(lastChild);
                }
            }

            // Save the updated document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}