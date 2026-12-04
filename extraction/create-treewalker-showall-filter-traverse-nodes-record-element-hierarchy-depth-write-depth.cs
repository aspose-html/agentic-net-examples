// Create a TreeWalker with ShowAll filter, traverse nodes, record element hierarchy depth, and write to depth.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div><p>Paragraph</p><span>Span</span></div><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
            // Load document from string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Create TreeWalker with SHOW_ALL filter
            ITreeWalker walker = document.CreateTreeWalker(
                document,
                NodeFilter.SHOW_ALL,
                null);

            List<string> lines = new List<string>();

            // Traverse nodes
            while (walker.NextNode() != null)
            {
                Node current = walker.CurrentNode;
                if (current is HTMLElement element)
                {
                    // Compute depth by counting ancestors
                    int depth = 0;
                    Node parent = element.ParentNode;
                    while (parent != null)
                    {
                        depth++;
                        parent = parent.ParentNode;
                    }

                    string line = $"{element.TagName.ToLower()} depth: {depth}";
                    lines.Add(line);
                }
            }

            // Write depths to file
            string outputPath = "depth.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Depth information written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}