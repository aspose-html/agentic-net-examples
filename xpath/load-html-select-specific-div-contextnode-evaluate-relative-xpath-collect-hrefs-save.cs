// Load an HTML file, select a specific div as contextNode, evaluate ".//a" relative XPath, collect hrefs, and save.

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
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id=\"target\"><a href=\"https://example.com/1\">Link1</a><a href=\"https://example.com/2\">Link2</a></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var contextNode = document.QuerySelector("#target");
            if (contextNode == null)
            {
                Console.WriteLine("Target div not found.");
                return;
            }

            IXPathResult xpathResult = document.Evaluate(".//a", contextNode, null, Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator, null);
            var hrefs = new List<string>();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string href = element.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        hrefs.Add(href);
                    }
                }
            }

            string outputPath = "hrefs.txt";
            File.WriteAllLines(outputPath, hrefs);
            Console.WriteLine($"Collected {hrefs.Count} href(s). Saved to {outputPath}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}