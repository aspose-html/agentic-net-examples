// Obtain an IXPathResult by calling Document.Evaluate for "//Dealer" in XML, reuse for "//Car", and save total count.

using System;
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
            // Sample XML content
            string xmlContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<Dealership>
    <Dealer>
        <Name>Dealer One</Name>
        <Car>
            <Model>2006</Model>
        </Car>
        <Car>
            <Model>2010</Model>
        </Car>
    </Dealer>
    <Dealer>
        <Name>Dealer Two</Name>
        <Car>
            <Model>2008</Model>
        </Car>
    </Dealer>
</Dealership>";

            // Load the XML as an HTMLDocument (using the two‑argument constructor)
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(xmlContent, "about:blank");

            // Evaluate "//Dealer"
            Aspose.Html.Dom.XPath.IXPathResult dealersResult = doc.Evaluate(
                "//Dealer",
                doc,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            int dealerCount = 0;
            Aspose.Html.Dom.Node dealerNode;
            while ((dealerNode = dealersResult.IterateNext()) != null)
            {
                dealerCount++;
            }

            // Reuse the IXPathResult variable for "//Car"
            dealersResult = doc.Evaluate(
                "//Car",
                doc,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            int carCount = 0;
            Aspose.Html.Dom.Node carNode;
            while ((carNode = dealersResult.IterateNext()) != null)
            {
                carCount++;
            }

            int totalCount = dealerCount + carCount;

            // Save the total count to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "totalCount.txt");
            File.WriteAllText(outputPath, totalCount.ToString());

            Console.WriteLine($"Dealers: {dealerCount}, Cars: {carCount}, Total: {totalCount}");
            Console.WriteLine($"Total count saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}