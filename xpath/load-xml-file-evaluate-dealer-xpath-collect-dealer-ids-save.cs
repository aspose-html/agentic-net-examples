// Load an XML file, evaluate "//Dealer[descendant::Car[descendant::Price > 50000]]" XPath, collect Dealer IDs, and save.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string inputPath = "dealers.xml";
            string outputPath = "DealerIds.txt";

            // Create a minimal sample XML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealers>
    <Dealer id=""D001"">
        <Car>
            <Model>ModelX</Model>
            <Price>60000</Price>
        </Car>
        <Car>
            <Model>ModelY</Model>
            <Price>45000</Price>
        </Car>
    </Dealer>
    <Dealer id=""D002"">
        <Car>
            <Model>ModelZ</Model>
            <Price>75000</Price>
        </Car>
    </Dealer>
    <Dealer id=""D003"">
        <Car>
            <Model>ModelA</Model>
            <Price>30000</Price>
        </Car>
    </Dealer>
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select dealers with a car priced over 50000
            var dealersResult = doc.Evaluate(
                "//Dealer[descendant::Car[descendant::Price > 50000]]",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect dealer IDs
            var dealerIds = new List<string>();
            Aspose.Html.Dom.Node dealerNode;
            while ((dealerNode = dealersResult.IterateNext()) != null)
            {
                var element = dealerNode as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string id = element.GetAttribute("id");
                    if (!string.IsNullOrEmpty(id))
                    {
                        dealerIds.Add(id);
                    }
                }
            }

            // Save the collected IDs to a text file
            File.WriteAllLines(outputPath, dealerIds);

            Console.WriteLine($"Found {dealerIds.Count} dealer(s) with cars priced over 50000.");
            Console.WriteLine($"Dealer IDs saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}