// Load an HTML file, select the first table as contextNode, evaluate ".//tr/td" XPath, collect cell texts, and save.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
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
            string outputPath = "cells.txt";

            // Create a minimal HTML file with a table if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
    <tr><td>Cell 1</td><td>Cell 2</td></tr>
    <tr><td>Cell 3</td><td>Cell 4</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all table elements
            HTMLCollection tables = document.GetElementsByTagName("table");

            if (tables.Length == 0)
            {
                Console.WriteLine("No tables found in the document.");
                return;
            }

            // Use the first table as the context node
            Node tableNode = tables[0];

            // Evaluate XPath to select all td cells under any tr within the table
            IXPathResult xpathResult = document.Evaluate(
                ".//tr/td",
                tableNode,
                null,
                XPathResultType.UnorderedNodeIterator,
                null) as IXPathResult;

            if (xpathResult == null)
            {
                Console.WriteLine("XPath evaluation failed.");
                return;
            }

            // Collect cell texts
            List<string> cellTexts = new List<string>();
            Node cellNode;
            while ((cellNode = xpathResult.IterateNext()) != null)
            {
                string text = cellNode.TextContent?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    cellTexts.Add(text);
                }
            }

            // Save the collected texts to a file
            File.WriteAllLines(outputPath, cellTexts);
            Console.WriteLine($"Extracted {cellTexts.Count} cell(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}