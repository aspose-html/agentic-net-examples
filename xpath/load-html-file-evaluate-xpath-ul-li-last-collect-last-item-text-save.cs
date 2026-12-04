// Load an HTML file, evaluate XPathResultType.Any expression "//ul/li[last()]" XPath, collect text of last items, and save.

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
            string outputPath = "output.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<ul>
<li>Item 1</li>
<li>Item 2</li>
<li>Item 3</li>
</ul>
<ul>
<li>Alpha</li>
<li>Beta</li>
<li>Gamma</li>
</ul>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to get the last <li> of each <ul>
            var result = document.Evaluate("//ul/li[last()]",
                                            document,
                                            null,
                                            Aspose.Html.Dom.XPath.XPathResultType.Any,
                                            null);

            // Collect the text of each matched node
            var texts = new List<string>();
            for (Aspose.Html.Dom.Node node; (node = result.IterateNext()) != null;)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    texts.Add(element.InnerHTML);
                }
            }

            // Save the collected texts to a file
            File.WriteAllLines(outputPath, texts);

            Console.WriteLine("XPath evaluation completed. Results saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}