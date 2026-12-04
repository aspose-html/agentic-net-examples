// Load an HTML file, evaluate "//*[@id='main']" XPath, retrieve tag name, and save to a text file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id='main'>Content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Evaluate XPath to find the element with id='main'
                IXPathResult xpathResult = document.Evaluate(
                    "//*[@id='main']",
                    document,
                    null,
                    XPathResultType.FirstOrderedNode,
                    null);

                // Get the first matching node
                Node node = xpathResult.SingleNodeValue;

                // Retrieve the tag name if the node is an element
                string tagName = string.Empty;
                if (node is Element element)
                {
                    tagName = element.TagName;
                }

                // Save the tag name to a text file
                File.WriteAllText(outputPath, tagName);
            }

            Console.WriteLine("Tag name extracted and saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}