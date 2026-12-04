// Load an XML file, evaluate "//Car[descendant::Model > 2010]/parent::Cars/@Category" XPath, collect category values, and save.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XML file
            string inputPath = "sample.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Cars Category=""Luxury"">
    <Car>
        <Model>2015</Model>
    </Car>
</Cars>
<Cars Category=""Economy"">
    <Car>
        <Model>2005</Model>
    </Car>
</Cars>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML (as HTMLDocument)
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to get @Category attributes of Cars elements that have a Car with Model > 2010
            var xpathResult = doc.Evaluate(
                "//Car[descendant::Model > 2010]/parent::Cars/@Category",
                doc,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect category values
            var categories = new List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                // For attribute nodes, NodeValue holds the attribute value
                categories.Add(node.NodeValue);
            }

            // Save categories to a text file
            string outputPath = "categories.txt";
            File.WriteAllLines(outputPath, categories);

            Console.WriteLine($"XPath evaluation completed. Found {categories.Count} category(ies).");
            Console.WriteLine($"Results saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}