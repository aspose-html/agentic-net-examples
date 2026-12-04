// Load a local HTML document, compile an XPath expression selecting elements with a specific class, evaluate it, and write the IDs of matching elements to a CSV file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "result.csv";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div id=""item1"" class=""target"">First</div>
    <p id=""item2"" class=""target"">Second</p>
    <span id=""item3"">Not target</span>
    <section id=""item4"" class=""target"">Third</section>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Compile the XPath expression to select elements with class 'target'
            Aspose.Html.Dom.XPath.IXPathExpression expression = document.CreateExpression("//*[@class='target']", null);

            // Evaluate the expression, expecting an unordered node iterator result
            Aspose.Html.Dom.XPath.IXPathResult result = expression.Evaluate(
                document,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect IDs of matching elements
            List<string> ids = new List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string id = element.GetAttribute("id");
                    if (!string.IsNullOrEmpty(id))
                    {
                        ids.Add(id);
                    }
                }
            }

            // Write IDs to a CSV file (one ID per line)
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (string id in ids)
                {
                    writer.WriteLine(id);
                }
            }

            Console.WriteLine("Extraction completed. IDs written to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}