// Load an XML file, evaluate "//Car[descendant::Price > 30000]/@CarID" XPath, collect CarIDs, and save to a text file.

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
            string inputPath = "cars.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Cars>
  <Car CarID=""C001""><Price>25000</Price></Car>
  <Car CarID=""C002""><Price>35000</Price></Car>
  <Car CarID=""C003""><Price>40000</Price></Car>
</Cars>";
                File.WriteAllText(inputPath, sampleXml);
            }

            HTMLDocument doc = new HTMLDocument(inputPath);
            IXPathResult xpathResult = doc.Evaluate("//Car[descendant::Price > 30000]/@CarID", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            List<string> carIds = new List<string>();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                carIds.Add(node.TextContent);
            }

            string outputPath = "CarIds.txt";
            File.WriteAllLines(outputPath, carIds);
            Console.WriteLine($"Extracted {carIds.Count} CarID(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}