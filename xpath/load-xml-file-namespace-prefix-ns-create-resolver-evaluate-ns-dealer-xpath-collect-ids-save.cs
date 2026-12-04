// Load an XML file with namespace prefix "ns", create resolver, evaluate "//ns:Dealer" XPath, collect IDs, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XML file with namespace prefix "ns"
            string inputPath = "sample.xml";
            string xmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Root xmlns:ns=""http://example.com/ns"">
    <ns:Dealer ID=""D001""/>
    <ns:Dealer ID=""D002""/>
    <ns:Dealer ID=""D003""/>
</Root>";
            File.WriteAllText(inputPath, xmlContent);

            // Load the XML file as an HTMLDocument
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Create a namespace resolver
            var resolver = doc.CreateNSResolver(doc);

            // Evaluate XPath to select all ns:Dealer elements
            Aspose.Html.Dom.XPath.IXPathResult dealers = doc.Evaluate(
                "//ns:Dealer",
                doc,
                resolver,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect IDs
            List<string> ids = new List<string>();
            Aspose.Html.Dom.Node dealerNode;
            while ((dealerNode = dealers.IterateNext()) != null)
            {
                Aspose.Html.HTMLElement element = dealerNode as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string id = element.GetAttribute("ID");
                    if (!string.IsNullOrEmpty(id))
                    {
                        ids.Add(id);
                    }
                }
            }

            // Save IDs to a text file
            string outputPath = "dealer_ids.txt";
            File.WriteAllLines(outputPath, ids);

            Console.WriteLine("Dealer IDs extracted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}