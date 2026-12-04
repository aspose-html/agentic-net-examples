// Evaluate XPath "//a[starts-with(@href,'#')]" in chapter.html, and list internal link hrefs in internal_links.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output file paths
            string inputPath = "chapter.html";
            string outputPath = "internal_links.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Chapter</title></head>
<body>
    <a href=""#section1"">Section 1</a>
    <a href=""#section2"">Section 2</a>
    <a href=""https://example.com"">External Link</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Evaluate XPath to select internal anchor links
            IXPathResult xpathResult = document.Evaluate(
                "//a[starts-with(@href,'#')]",
                document,
                null,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Collect href values
            List<string> internalHrefs = new List<string>();
            Node node = xpathResult.IterateNext();
            while (node != null)
            {
                Element element = node as Element;
                if (element != null)
                {
                    string href = element.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        internalHrefs.Add(href);
                    }
                }
                node = xpathResult.IterateNext();
            }

            // Write the hrefs to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (string href in internalHrefs)
                {
                    writer.WriteLine(href);
                }
            }

            Console.WriteLine("Internal links have been written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}