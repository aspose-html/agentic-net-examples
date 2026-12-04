// Load an XML file, evaluate "//Dealer[descendant::Car[descendant::Model > 2005]]" XPath, collect Dealer/@ID, and save.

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
            // Prepare sample XML file
            string inputPath = "dealers.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealers>
    <Dealer ID=""D001"">
        <Car>
            <Model>2004</Model>
        </Car>
    </Dealer>
    <Dealer ID=""D002"">
        <Car>
            <Model>2006</Model>
        </Car>
    </Dealer>
    <Dealer ID=""D003"">
        <Car>
            <Model>2010</Model>
        </Car>
    </Dealer>
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select dealers with a car model > 2005
            IXPathResult dealers = doc.Evaluate(
                "//Dealer[descendant::Car[descendant::Model > 2005]]",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            List<string> dealerIds = new List<string>();
            Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                // Get the ID attribute of the dealer
                IXPathResult idResult = doc.Evaluate(
                    "@ID",
                    dealerNode,
                    doc.CreateNSResolver(doc),
                    Aspose.Html.Dom.XPath.XPathResultType.String,
                    null);
                string id = idResult.StringValue;
                dealerIds.Add(id);
            }

            // Save the collected IDs to an output file
            string outputPath = "DealerIds.txt";
            File.WriteAllLines(outputPath, dealerIds);
            Console.WriteLine($"Collected {dealerIds.Count} dealer IDs. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}