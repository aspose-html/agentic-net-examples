// Load XML, select Dealer node as context, evaluate ".//Car[descendant::Model > 2005]/@CarID", collect CarIDs, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample XML content
            string xmlContent = @"<Dealers>
    <Dealer>
        <Car CarID='1'>
            <Model>2006</Model>
        </Car>
        <Car CarID='2'>
            <Model>2004</Model>
        </Car>
    </Dealer>
    <Dealer>
        <Car CarID='3'>
            <Model>2008</Model>
        </Car>
    </Dealer>
</Dealers>";

            // Load XML into an HTMLDocument (using the two‑argument constructor)
            var doc = new Aspose.Html.HTMLDocument(xmlContent, "about:blank");

            // Prepare list to collect CarID values
            var carIds = new List<string>();

            // Select all Dealer nodes
            var dealersResult = doc.Evaluate("//Dealer", doc, null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator, null);

            Aspose.Html.Dom.Node dealerNode;
            while ((dealerNode = dealersResult.IterateNext()) != null)
            {
                // Evaluate XPath for CarID attributes within the current Dealer context
                var carIdResult = doc.Evaluate(".//Car[descendant::Model > 2005]/@CarID",
                    dealerNode, null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator, null);

                Aspose.Html.Dom.Node attrNode;
                while ((attrNode = carIdResult.IterateNext()) != null)
                {
                    // Attribute node value holds the CarID
                    string carId = attrNode.NodeValue?.ToString();
                    if (!string.IsNullOrEmpty(carId))
                    {
                        carIds.Add(carId);
                    }
                }
            }

            // Save collected CarIDs to a text file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CarIDs.txt");
            File.WriteAllLines(outputPath, carIds);

            Console.WriteLine($"Collected {carIds.Count} CarID(s). Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}