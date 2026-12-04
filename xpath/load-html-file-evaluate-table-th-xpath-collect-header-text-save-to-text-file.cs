// Load an HTML file, evaluate "//table//th" XPath, collect header text, and save to a text file.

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
            string outputPath = "headers.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><table><tr><th>Header1</th><th>Header2</th></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Evaluate XPath to select all <th> elements inside any table
            IXPathResult xpathResult = document.Evaluate(
                "//table//th",
                document,
                null,
                XPathResultType.OrderedNodeIterator,
                null);

            List<string> headers = new List<string>();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                string text = (node as Element)?.TextContent?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    headers.Add(text);
                }
            }

            // Save the collected header texts to a text file
            File.WriteAllLines(outputPath, headers);
            Console.WriteLine($"Extracted {headers.Count} header(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}