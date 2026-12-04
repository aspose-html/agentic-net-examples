// Load an XML file, evaluate "//Car[descendant::Model > 2010]/ancestor::Dealer/@Name" XPath, collect dealer names, and save.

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
                string sampleXml = @"<Dealers>
  <Dealer Name=""DealerA"">
    <Car>
      <Model>2012</Model>
    </Car>
  </Dealer>
  <Dealer Name=""DealerB"">
    <Car>
      <Model>2009</Model>
    </Car>
  </Dealer>
  <Dealer Name=""DealerC"">
    <Car>
      <Model>2015</Model>
    </Car>
  </Dealer>
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load XML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to get dealer name attributes
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                "//Car[descendant::Model > 2010]/ancestor::Dealer/@Name",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            List<string> dealerNames = new List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                // For attribute nodes, NodeValue contains the attribute value
                dealerNames.Add(node.NodeValue);
            }

            // Save dealer names to a text file
            string outputPath = "dealers.txt";
            File.WriteAllLines(outputPath, dealerNames);

            Console.WriteLine($"Found {dealerNames.Count} dealer(s). Names saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}