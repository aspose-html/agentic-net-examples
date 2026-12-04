// Load a local HTML document, select elements with QuerySelectorAll('.nav > li'), remove each using RemoveChild, and write the number of removed nodes to a report.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "report.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<nav class='nav'>
    <ul>
        <li>Item 1</li>
        <li>Item 2</li>
        <li>Item 3</li>
    </ul>
</nav>
<div>Other content</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Select all <li> elements that are direct children of .nav
                Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll(".nav > li");

                int removedCount = 0;

                // Iterate backwards to safely remove nodes
                for (int i = nodes.Length - 1; i >= 0; i--)
                {
                    Node node = nodes[i];
                    if (node != null && node.ParentNode != null)
                    {
                        node.ParentNode.RemoveChild(node);
                        removedCount++;
                    }
                }

                // Optionally save the modified document (not required for the report)
                // document.Save("modified.html");

                // Write the report
                File.WriteAllText(outputPath, $"Removed nodes: {removedCount}");
                Console.WriteLine($"Report written to '{outputPath}'. Removed nodes: {removedCount}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}