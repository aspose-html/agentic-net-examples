// Load an XML file, evaluate ".//Car[descendant::Model > 2005]/@CarID" relative to each Dealer node, collect CarIDs, and save.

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
            // Prepare sample XML file
            string inputPath = "sample.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealers>
    <Dealer>
        <Name>Dealer A</Name>
        <Car CarID=""C001"">
            <Model>2004</Model>
        </Car>
        <Car CarID=""C002"">
            <Model>2006</Model>
        </Car>
    </Dealer>
    <Dealer>
        <Name>Dealer B</Name>
        <Car CarID=""C003"">
            <Model>2008</Model>
        </Car>
    </Dealer>
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load XML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Find Dealer nodes that have Car with Model > 2005
            IXPathResult dealers = doc.Evaluate(
                "//Dealer[descendant::Car[descendant::Model > 2005]]",
                doc,
                doc.CreateNSResolver(doc),
                XPathResultType.Any,
                null);

            List<string> carIds = new List<string>();

            Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                // Evaluate CarID attributes for Cars with Model > 2005 under this dealer
                IXPathResult carIdResult = doc.Evaluate(
                    ".//Car[descendant::Model > 2005]/@CarID",
                    dealerNode,
                    doc.CreateNSResolver(doc),
                    XPathResultType.Any,
                    null);

                Node carIdNode;
                while ((carIdNode = carIdResult.IterateNext()) != null)
                {
                    string id = carIdNode.TextContent;
                    if (!string.IsNullOrEmpty(id))
                    {
                        carIds.Add(id);
                    }
                }
            }

            // Save collected CarIDs to a text file
            string outputPath = "CarIDs.txt";
            File.WriteAllLines(outputPath, carIds);

            Console.WriteLine($"Collected {carIds.Count} CarID(s). Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}