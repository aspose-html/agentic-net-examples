// Load a local HTML document, create a NodeIterator starting at a div, filter nodes by node type during iteration, and write the filtered node names to a report.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class ElementNodeFilter : NodeFilter
{
    public override short AcceptNode(Node n)
    {
        return n.NodeType == Node.ELEMENT_NODE ? FILTER_ACCEPT : FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string htmlPath = Path.Combine(inputFolder, "sample.html");
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<div id='root'>
    <p>Paragraph 1</p>
    <span>Span text</span>
    <div>
        <a href='#'>Link</a>
    </div>
</div>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            HTMLDocument document = new HTMLDocument(htmlPath);

            HTMLElement startDiv = document.QuerySelector("div") as HTMLElement;
            if (startDiv == null)
                throw new Exception("No <div> element found in the document.");

            INodeIterator iterator = document.CreateNodeIterator(
                startDiv,
                NodeFilter.SHOW_ALL,
                new ElementNodeFilter()
            );

            List<string> nodeNames = new List<string>();
            Node currentNode;
            while ((currentNode = iterator.NextNode()) != null)
            {
                nodeNames.Add(currentNode.LocalName);
            }

            string reportPath = Path.Combine(outputFolder, "report.txt");
            File.WriteAllLines(reportPath, nodeNames);
            Console.WriteLine($"Report written to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}