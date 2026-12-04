// Load an XML file, evaluate "//Dealer[starts-with(@Name,'A')]" XPath, collect Name attributes, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XML file if it does not exist
            string inputPath = "dealers.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0""?>
<Dealers>
    <Dealer Name=""Alpha Motors""/>
    <Dealer Name=""Beta Autos""/>
    <Dealer Name=""Apex Cars""/>
    <Dealer Name=""Gamma Vehicles""/>
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select dealers whose Name starts with 'A'
            Aspose.Html.Dom.XPath.IXPathResult dealersResult = doc.Evaluate(
                "//Dealer[starts-with(@Name,'A')]",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            var dealerNames = new List<string>();
            Aspose.Html.Dom.Node dealerNode;
            while ((dealerNode = dealersResult.IterateNext()) != null)
            {
                // Get the Name attribute value for each selected dealer
                Aspose.Html.Dom.XPath.IXPathResult nameResult = doc.Evaluate(
                    "@Name",
                    dealerNode,
                    doc.CreateNSResolver(doc),
                    Aspose.Html.Dom.XPath.XPathResultType.String,
                    null);

                string name = nameResult.StringValue;
                dealerNames.Add(name);
            }

            // Save the collected names to a text file
            string outputPath = "DealerNames.txt";
            File.WriteAllLines(outputPath, dealerNames);

            Console.WriteLine("Dealer names starting with 'A' have been saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}