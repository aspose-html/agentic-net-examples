// Load an HTML file, evaluate XPathResultType.Any expression "//link[@rel='icon']/@href" XPath, collect href values, and save to a text file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "icons.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head>
    <link rel='icon' href='favicon1.ico' />
    <link rel='icon' href='favicon2.png' />
    <link rel='stylesheet' href='style.css' />
</head>
<body>
    <p>Hello, World!</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select href attributes of link elements with rel='icon'
            string xpath = "//link[@rel='icon']/@href";
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                xpath,
                document,
                document.CreateNSResolver(document),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect href values
            var hrefs = new List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                // For attribute nodes, NodeValue contains the attribute value
                if (node != null && node.NodeValue != null)
                {
                    hrefs.Add(node.NodeValue);
                }
            }

            // Save the collected hrefs to a text file
            File.WriteAllLines(outputPath, hrefs);

            Console.WriteLine($"Extracted {hrefs.Count} icon href(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}