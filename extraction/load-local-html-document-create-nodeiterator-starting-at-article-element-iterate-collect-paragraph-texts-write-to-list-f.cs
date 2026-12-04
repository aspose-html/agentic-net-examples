// Load a local HTML document, create a NodeIterator starting at the article element, iterate and collect all paragraph texts, and write them to a list file.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "paragraphs.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<article>
<p>First paragraph.</p>
<p>Second paragraph.</p>
<p>Third paragraph.</p>
</article>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Get the first <article> element
            HTMLCollection articles = doc.GetElementsByTagName("article");
            if (articles.Length == 0)
                throw new InvalidOperationException("No <article> element found in the document.");

            HTMLElement articleElement = (HTMLElement)articles[0];

            // Create a NodeIterator starting at the article element
            INodeIterator iterator = doc.CreateNodeIterator(articleElement);

            // Collect paragraph texts
            List<string> paragraphs = new List<string>();
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                if (node.NodeType == Node.ELEMENT_NODE)
                {
                    HTMLElement element = (HTMLElement)node;
                    if (string.Equals(element.TagName, "p", StringComparison.OrdinalIgnoreCase))
                    {
                        // TextContent contains the textual content of the element
                        string text = element.TextContent;
                        if (!string.IsNullOrEmpty(text))
                            paragraphs.Add(text);
                    }
                }
            }

            // Write collected texts to the output file
            File.WriteAllLines(outputPath, paragraphs);
            Console.WriteLine($"Extracted {paragraphs.Count} paragraph(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}