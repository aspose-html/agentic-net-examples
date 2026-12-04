// Load an XML file, evaluate "//Dealer" XPath, collect Dealer/@Name, and save to a text file.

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
            // Define input and output file paths
            string inputPath = "dealers.xml";
            string outputPath = "dealer_names.txt";

            // Create a minimal XML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealers>
    <Dealer Name=""Alpha Motors"" />
    <Dealer Name=""Beta Autos"" />
    <Dealer Name=""Gamma Cars"" />
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Evaluate XPath to select all Dealer elements
            IXPathResult dealers = doc.Evaluate("//Dealer", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            // Collect Dealer/@Name values
            List<string> dealerNames = new List<string>();
            Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                IXPathResult nameResult = doc.Evaluate("@Name", dealerNode, doc.CreateNSResolver(doc), XPathResultType.String, null);
                string name = nameResult.StringValue;
                dealerNames.Add(name);
            }

            // Save the names to a text file
            File.WriteAllLines(outputPath, dealerNames);

            Console.WriteLine($"Extracted {dealerNames.Count} dealer names to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}