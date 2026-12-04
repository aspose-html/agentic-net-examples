// Load a local HTML document, create a TreeWalker for the footer, traverse and collect all link href attributes, and save them to a text file.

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
            // Prepare a minimal sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <footer>
        <a href=""https://example.com/page1"">Link 1</a>
        <a href=""https://example.com/page2"">Link 2</a>
        <div>
            <a href=""https://example.com/page3"">Link 3</a>
        </div>
    </footer>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Find the first <footer> element
                Aspose.Html.Collections.HTMLCollection footers = document.GetElementsByTagName("footer");
                if (footers.Length == 0)
                {
                    Console.WriteLine("No <footer> element found.");
                    return;
                }

                Aspose.Html.Dom.Element footer = footers[0] as Aspose.Html.Dom.Element;
                if (footer == null)
                {
                    Console.WriteLine("Footer element is not a valid DOM element.");
                    return;
                }

                // Create a TreeWalker to traverse the footer subtree (elements only)
                ITreeWalker walker = document.CreateTreeWalker(
                    footer,
                    NodeFilter.SHOW_ELEMENT,
                    null);

                // Collect href attributes from all <a> elements
                List<string> hrefs = new List<string>();

                // Include the starting node
                Node current = walker.CurrentNode;
                if (current is Aspose.Html.Dom.Element elem && elem.TagName.Equals("a", StringComparison.OrdinalIgnoreCase))
                {
                    string href = elem.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                        hrefs.Add(href);
                }

                // Walk through the rest of the nodes
                while ((current = walker.NextNode()) != null)
                {
                    if (current is Aspose.Html.Dom.Element element && element.TagName.Equals("a", StringComparison.OrdinalIgnoreCase))
                    {
                        string href = element.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                            hrefs.Add(href);
                    }
                }

                // Save the collected hrefs to a text file
                string outputPath = "footer_links.txt";
                File.WriteAllLines(outputPath, hrefs);
                Console.WriteLine($"Collected {hrefs.Count} link(s). Saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}