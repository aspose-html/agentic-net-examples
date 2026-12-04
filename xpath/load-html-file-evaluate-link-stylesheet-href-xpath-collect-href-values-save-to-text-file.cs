// Load an HTML file, evaluate "//link[@rel='stylesheet']/@href" XPath, collect href values, and save to a text file.

using System;
using System.IO;
using System.Collections.Generic;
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
            string outputPath = "styles.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""styles/main.css"">
    <link rel=""stylesheet"" href=""https://example.com/theme.css"">
</head>
<body>
    <p>Hello World!</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Evaluate XPath to select href attributes of stylesheet links
                IXPathResult xpathResult = document.Evaluate(
                    "//link[@rel='stylesheet']/@href",
                    document.DocumentElement,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                List<string> hrefValues = new List<string>();
                Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    if (node.NodeValue != null)
                    {
                        hrefValues.Add(node.NodeValue);
                    }
                }

                // Save the collected href values to a text file
                File.WriteAllLines(outputPath, hrefValues);
            }

            Console.WriteLine("Href values extracted and saved to '{0}'.", outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}