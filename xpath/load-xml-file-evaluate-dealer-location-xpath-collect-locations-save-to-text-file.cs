// Load an XML file, evaluate "//Dealer/@Location" XPath, collect locations, and save to a text file.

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
            string inputPath = "dealers.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = "<Dealers><Dealer Location=\"New York\" /><Dealer Location=\"Los Angeles\" /><Dealer Location=\"Chicago\" /></Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            HTMLDocument doc = new HTMLDocument(inputPath);
            IXPathResult result = doc.Evaluate("//Dealer/@Location", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            List<string> locations = new List<string>();
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                locations.Add(node.TextContent);
            }

            string outputPath = "locations.txt";
            File.WriteAllLines(outputPath, locations);
            Console.WriteLine($"Extracted {locations.Count} locations to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}