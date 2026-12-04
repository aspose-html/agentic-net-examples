// Load an XML file, evaluate "//Dealer[not(@Closed='true')]" XPath, collect ID attributes, and save.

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
            string inputPath = "dealers.xml";
            string outputPath = "dealer_ids.txt";

            // Create a sample XML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealers>
    <Dealer ID=""D001"" Closed=""false"">
        <Name>Alpha Motors</Name>
    </Dealer>
    <Dealer ID=""D002"" Closed=""true"">
        <Name>Beta Autos</Name>
    </Dealer>
    <Dealer ID=""D003"">
        <Name>Gamma Cars</Name>
    </Dealer>
</Dealers>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Evaluate XPath to select dealers that are not closed
            IXPathResult dealers = doc.Evaluate("//Dealer[not(@Closed='true')]", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            List<string> dealerIds = new List<string>();
            Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                Element dealerElement = dealerNode as Element;
                if (dealerElement != null)
                {
                    string id = dealerElement.GetAttribute("ID");
                    if (!string.IsNullOrEmpty(id))
                    {
                        dealerIds.Add(id);
                    }
                }
            }

            // Save the collected IDs to a text file
            File.WriteAllLines(outputPath, dealerIds);

            Console.WriteLine("Collected Dealer IDs saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}