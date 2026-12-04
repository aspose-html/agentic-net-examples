// Load an HTML file, evaluate "//footer//a" XPath, collect href attributes, and save to a text file.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "links.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <footer>
        <a href=""https://example.com/page1"">Page 1</a>
        <a href=""https://example.com/page2"">Page 2</a>
    </footer>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Evaluate XPath to select all <a> elements inside <footer>
                IXPathResult xpathResult = document.Evaluate(
                    "//footer//a",
                    document,
                    null,
                    XPathResultType.UnorderedNodeIterator,
                    null);

                List<string> hrefs = new List<string>();
                Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string href = element.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            hrefs.Add(href);
                        }
                    }
                }

                // Save the collected href attributes to a text file
                File.WriteAllLines(outputPath, hrefs);
                Console.WriteLine($"Extracted {hrefs.Count} link(s) and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}