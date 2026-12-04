// Load a local HTML document, locate a child node by ID with GetElementById, remove it using RemoveChild, and write the remaining sibling count to a file.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<div id=\"targetId\">Remove me</div>" +
                                    "<div>Sibling1</div>" +
                                    "<div>Sibling2</div>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the element by ID and remove it
            Aspose.Html.Dom.Element element = document.GetElementById("targetId");
            if (element != null && element.ParentNode != null)
            {
                element.ParentNode.RemoveChild(element);
            }

            // Determine the sibling count of the parent node after removal
            int siblingCount = 0;
            if (element != null && element.ParentNode != null)
            {
                siblingCount = element.ParentNode.ChildNodes.Length;
            }
            else
            {
                // Fallback: count children of the body element
                siblingCount = document.Body.ChildNodes.Length;
            }

            // Write the sibling count to the output file
            File.WriteAllText(outputPath, siblingCount.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}