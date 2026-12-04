// Load a local HTML document, compile an XPath selecting elements with class 'active', evaluate it, and write their IDs to a CSV file.

using System;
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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputCsvPath = "active_ids.csv";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div id=""item1"" class=""active"">First</div>
    <p id=""item2"" class=""inactive"">Second</p>
    <span id=""item3"" class=""active"">Third</span>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Evaluate XPath to select elements with class 'active'
            IXPathResult xpathResult = document.Evaluate(
                "//*[contains(concat(' ', normalize-space(@class), ' '), ' active ')]",
                document,
                null,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Open CSV writer
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                writer.WriteLine("Id");

                // Iterate over the XPath result nodes
                Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    HTMLElement element = node as HTMLElement;
                    if (element != null)
                    {
                        string id = element.GetAttribute("id");
                        if (!string.IsNullOrEmpty(id))
                        {
                            writer.WriteLine(id);
                        }
                    }
                }
            }

            Console.WriteLine("Active element IDs have been written to: " + outputCsvPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}