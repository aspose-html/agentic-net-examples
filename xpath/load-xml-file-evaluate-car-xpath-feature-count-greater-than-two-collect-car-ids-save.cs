// Load an XML file, evaluate "//Car[count(descendant::Feature)>2]/@CarID" XPath, collect CarIDs, and save.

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
            // Prepare sample XML file if it does not exist
            string inputPath = "cars.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Cars>
    <Car CarID=""C001"">
        <Feature>Air Conditioning</Feature>
        <Feature>Sunroof</Feature>
        <Feature>Leather Seats</Feature>
    </Car>
    <Car CarID=""C002"">
        <Feature>Bluetooth</Feature>
        <Feature>Backup Camera</Feature>
    </Car>
    <Car CarID=""C003"">
        <Feature>Navigation</Feature>
        <Feature>Heated Seats</Feature>
        <Feature>Parking Sensors</Feature>
        <Feature>LED Headlights</Feature>
    </Car>
</Cars>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Evaluate XPath to select CarID attributes of Cars with more than 2 Feature descendants
            IXPathResult result = doc.Evaluate(
                "//Car[count(descendant::Feature)>2]/@CarID",
                doc,
                doc.CreateNSResolver(doc),
                XPathResultType.Any,
                null);

            // Collect CarID values
            List<string> carIds = new List<string>();
            Node node = result.IterateNext();
            while (node != null)
            {
                carIds.Add(node.TextContent);
                node = result.IterateNext();
            }

            // Save the collected CarIDs to a text file
            string outputPath = "carids.txt";
            File.WriteAllLines(outputPath, carIds);

            Console.WriteLine($"Found {carIds.Count} CarID(s). Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}