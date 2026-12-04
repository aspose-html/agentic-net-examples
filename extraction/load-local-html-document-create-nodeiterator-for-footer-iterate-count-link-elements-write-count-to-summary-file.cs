// Load a local HTML document, create a NodeIterator for the footer, iterate and count link elements, and write the count to a summary file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string summaryPath = "summary.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><footer>" +
                                    "<a href=\"link1.html\">Link1</a>" +
                                    "<a href=\"link2.html\">Link2</a>" +
                                    "<a href=\"link3.html\">Link3</a>" +
                                    "</footer></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get the first <footer> element
                HTMLCollection footers = document.GetElementsByTagName("footer");
                if (footers.Length == 0)
                {
                    Console.WriteLine("No <footer> element found.");
                    return;
                }

                Element footer = footers[0] as Element;
                if (footer == null)
                {
                    Console.WriteLine("Footer element is not an Element.");
                    return;
                }

                // Create a NodeIterator for the footer (show only element nodes)
                INodeIterator iterator = document.CreateNodeIterator(
                    footer,
                    NodeFilter.SHOW_ELEMENT,
                    null);

                int linkCount = 0;
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    if (node.NodeType == Node.ELEMENT_NODE)
                    {
                        Element elem = node as Element;
                        if (elem != null && string.Equals(elem.NodeName, "a", StringComparison.OrdinalIgnoreCase))
                        {
                            linkCount++;
                        }
                    }
                }

                // Detach the iterator
                iterator.Detach();

                // Write the count to a summary file
                string summaryText = $"Link count in footer: {linkCount}";
                File.WriteAllText(summaryPath, summaryText);
                Console.WriteLine(summaryText);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}