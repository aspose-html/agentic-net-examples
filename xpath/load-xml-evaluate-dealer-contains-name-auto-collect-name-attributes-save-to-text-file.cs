// Load an XML file, evaluate "//Dealer[contains(@Name,'Auto')]" XPath, collect Name attributes, and save to a text file.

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
            string xmlPath = "dealers.xml";
            if (!File.Exists(xmlPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Dealers>
    <Dealer Name=""AutoWorld"" />
    <Dealer Name=""SuperCars"" />
    <Dealer Name=""AutoMart"" />
    <Dealer Name=""BikeShop"" />
</Dealers>";
                File.WriteAllText(xmlPath, sampleXml);
            }

            // Load XML as HTMLDocument
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(xmlPath);

            // Evaluate XPath to find dealers with 'Auto' in Name attribute
            IXPathResult dealers = doc.Evaluate(
                "//Dealer[contains(@Name,'Auto')]",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            List<string> dealerNames = new List<string>();
            Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                // Cast to Element to access attributes
                Element dealerElement = dealerNode as Element;
                if (dealerElement != null)
                {
                    string name = dealerElement.GetAttribute("Name");
                    if (!string.IsNullOrEmpty(name))
                    {
                        dealerNames.Add(name);
                    }
                }
            }

            // Save names to a text file
            string outputPath = "DealerNames.txt";
            File.WriteAllLines(outputPath, dealerNames);
            Console.WriteLine($"Found {dealerNames.Count} dealer(s). Names saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}