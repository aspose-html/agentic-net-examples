// Load an HTML file, evaluate XPathResultType.Any expression "//div[@class='header']" XPath, collect inner text, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "header_texts.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div class='header'>Header One</div>
    <div class='content'>Some content here.</div>
    <div class='header'>Header Two</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Evaluate XPath expression
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                    "//div[@class='header']",
                    document,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.Any,
                    null);

                // Collect inner text of matched nodes
                List<string> lines = new List<string>();
                Aspose.Html.Dom.Node node;
                while ((node = result.IterateNext()) != null)
                {
                    // TextContent contains the inner text of the node
                    lines.Add(node.TextContent);
                }

                // Save collected texts to a file
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Extracted {lines.Count} header(s) and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}