// Load an XML file, evaluate "//Car[descendant::Model > 2010]/self::Car/@CarID" XPath, collect CarIDs, and save.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "cars.xml";
            string outputPath = "carids.txt";

            // Create a minimal sample XML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Cars>
    <Car CarID=""C001"">
        <Model>2009</Model>
    </Car>
    <Car CarID=""C002"">
        <Model>2012</Model>
    </Car>
    <Car CarID=""C003"">
        <Model>2015</Model>
    </Car>
</Cars>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML content into an HTMLDocument (treated as generic markup)
            string xmlContent = File.ReadAllText(inputPath);
            var doc = new Aspose.Html.HTMLDocument(xmlContent, "about:blank");

            // Evaluate XPath to select CarID attributes of Car elements with Model > 2010
            string xpath = "//Car[descendant::Model > 2010]/self::Car/@CarID";
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                xpath,
                doc,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect CarID values
            var carIds = new List<string>();
            Aspose.Html.Dom.Node node = result.IterateNext();
            while (node != null)
            {
                // Attribute node's TextContent holds the attribute value
                carIds.Add(node.TextContent);
                node = result.IterateNext();
            }

            // Save the collected CarIDs to a text file
            File.WriteAllLines(outputPath, carIds);
            Console.WriteLine($"Extracted {carIds.Count} CarID(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}