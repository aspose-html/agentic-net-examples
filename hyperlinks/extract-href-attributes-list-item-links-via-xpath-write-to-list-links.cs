// Extract href attributes of list item links via XPath and write them to list_links.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with list item links
            string htmlContent = @"<html><body>
                <ul>
                    <li><a href=""https://example.com/1"">Link1</a></li>
                    <li><a href=""https://example.com/2"">Link2</a></li>
                    <li><a href=""https://example.com/3"">Link3</a></li>
                </ul>
            </body></html>";

            // Load HTML document from string (inline content)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // XPath to select all <a> elements inside <li>
                string xpath = "//li/a";

                // Evaluate XPath expression
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                    xpath,
                    document,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                // Collect href attributes
                List<string> hrefs = new List<string>();
                Aspose.Html.Dom.Node node = result.IterateNext();
                while (node != null)
                {
                    Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        string href = element.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            hrefs.Add(href);
                        }
                    }
                    node = result.IterateNext();
                }

                // Write hrefs to file
                string outputPath = "list_links.txt";
                File.WriteAllLines(outputPath, hrefs);
                Console.WriteLine($"Extracted {hrefs.Count} link(s) to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}