// Load an XML file, evaluate "//Dealer[descendant::Car[descendant::Model > 2005 and descendant::Price < 25000]]" XPath, collect CarID attributes, and save.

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
            string inputPath = "dealers.xml";
            if (!File.Exists(inputPath))
            {
                string sample = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealers>
  <Dealer>
    <Car CarID=""C001"">
      <Model>2006</Model>
      <Price>24000</Price>
    </Car>
    <Car CarID=""C002"">
      <Model>2004</Model>
      <Price>26000</Price>
    </Car>
  </Dealer>
  <Dealer>
    <Car CarID=""C003"">
      <Model>2008</Model>
      <Price>23000</Price>
    </Car>
  </Dealer>
</Dealers>";
                File.WriteAllText(inputPath, sample);
            }

            HTMLDocument doc = new HTMLDocument(inputPath);
            IXPathResult dealers = doc.Evaluate("//Dealer[descendant::Car[descendant::Model > 2005 and descendant::Price < 25000]]", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);
            Node dealer;
            List<string> carIds = new List<string>();

            while ((dealer = dealers.IterateNext()) != null)
            {
                IXPathResult ids = doc.Evaluate(".//Car/@CarID", dealer, doc.CreateNSResolver(doc), XPathResultType.Any, null);
                Node idNode;
                while ((idNode = ids.IterateNext()) != null)
                {
                    carIds.Add(idNode.TextContent);
                }
            }

            string outputPath = "CarIDs.txt";
            File.WriteAllLines(outputPath, carIds);
            Console.WriteLine("Car IDs saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}