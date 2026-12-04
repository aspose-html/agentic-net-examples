// Perform a depth‑first traversal to collect all text nodes into a list for bulk processing.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div>Hello <span>World</span></div><p>Another text</p></body></html>";

            // Load HTML from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a NodeIterator that visits only text nodes (depth‑first)
            INodeIterator iterator = document.CreateNodeIterator(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT,
                null);

            // Collect text node contents
            var textNodes = new List<string>();
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                // Text nodes expose their text via TextContent
                textNodes.Add(node.TextContent);
            }

            // Output collected texts
            Console.WriteLine("Collected text nodes:");
            foreach (var text in textNodes)
            {
                Console.WriteLine("- " + text);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}