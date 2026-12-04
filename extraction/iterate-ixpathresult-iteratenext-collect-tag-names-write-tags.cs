// Iterate IXPathResult with IterateNext, collect tag names, and write them to tags.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div><p>Paragraph</p><span>Span text</span></div>
    <ul><li>Item 1</li><li>Item 2</li></ul>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlPath);

            // Evaluate XPath to select all element nodes
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                "//*",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect tag names
            List<string> tags = new List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                // Ensure the node is an element
                if (node.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                {
                    var element = node as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        tags.Add(element.TagName.ToLower());
                    }
                }
            }

            // Write tag names to tags.txt
            string outputPath = "tags.txt";
            File.WriteAllLines(outputPath, tags);

            Console.WriteLine($"Collected {tags.Count} tag names and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}