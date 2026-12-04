// Load an XML file, evaluate "//Car[descendant::Model = 'ModelX']/@CarID" XPath, collect CarIDs, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "cars.xml";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Cars>
    <Car CarID=""1""><Model>ModelX</Model></Car>
    <Car CarID=""2""><Model>ModelY</Model></Car>
    <Car CarID=""3""><Model>ModelX</Model></Car>
</Cars>";
                System.IO.File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to get CarID attributes of cars with ModelX
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = doc.Evaluate(
                "//Car[descendant::Model = 'ModelX']/@CarID",
                doc,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            var carIds = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                // Attribute node value holds the CarID
                string value = node.NodeValue;
                if (!string.IsNullOrEmpty(value))
                {
                    carIds.Add(value);
                }
            }

            // Save collected CarIDs to a text file
            string outputPath = "CarIDs.txt";
            System.IO.File.WriteAllLines(outputPath, carIds);

            System.Console.WriteLine($"Collected {carIds.Count} CarID(s) and saved to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}