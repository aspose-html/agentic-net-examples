// Load an HTML file, evaluate "//ul/li[1]" XPath, collect text of first list items, and save.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<ul>
<li>Item 1A</li>
<li>Item 1B</li>
</ul>
<ul>
<li>Item 2A</li>
<li>Item 2B</li>
</ul>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select the first <li> of each <ul>
            IXPathResult xpathResult = document.Evaluate(
                "//ul/li[1]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect and display the text of each selected node
            List<string> firstItems = new List<string>();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                string text = node.TextContent;
                firstItems.Add(text);
                Console.WriteLine(text);
            }

            // Save the (unchanged) document to a new file
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}