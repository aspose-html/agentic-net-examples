// Load an XML file, select a Car node as contextNode, evaluate ".//Feature" XPath, collect feature values, and save.

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XML file if it does not exist
            string inputPath = "input.xml";
            if (!File.Exists(inputPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Cars>
    <Car>
        <Model>2020</Model>
        <Price>23000</Price>
        <Feature>Air Conditioning</Feature>
        <Feature>Sunroof</Feature>
        <Feature>Bluetooth</Feature>
    </Car>
    <Car>
        <Model>2018</Model>
        <Price>18000</Price>
        <Feature>Navigation</Feature>
        <Feature>Backup Camera</Feature>
    </Car>
</Cars>";
                File.WriteAllText(inputPath, sampleXml);
            }

            // Load the XML file as an HTMLDocument
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Select the first Car node as context
            Aspose.Html.Dom.XPath.IXPathResult carResult = doc.Evaluate("//Car", doc, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);
            Aspose.Html.Dom.Node carNode = carResult.IterateNext();

            if (carNode == null)
            {
                Console.WriteLine("No <Car> element found in the XML.");
                return;
            }

            // Evaluate ".//Feature" relative to the Car node
            Aspose.Html.Dom.XPath.IXPathResult featureResult = doc.Evaluate(".//Feature", carNode, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);

            var features = new List<string>();
            Aspose.Html.Dom.Node featureNode;
            while ((featureNode = featureResult.IterateNext()) != null)
            {
                // Get the text content of each Feature element
                string value = featureNode.TextContent;
                if (!string.IsNullOrEmpty(value))
                {
                    features.Add(value.Trim());
                }
            }

            // Create an output XML document with collected features
            var outDoc = new XmlDocument();
            XmlElement root = outDoc.CreateElement("Features");
            outDoc.AppendChild(root);

            foreach (string f in features)
            {
                XmlElement fe = outDoc.CreateElement("Feature");
                fe.InnerText = f;
                root.AppendChild(fe);
            }

            // Save the result
            string outputPath = "features.xml";
            outDoc.Save(outputPath);
            Console.WriteLine($"Extracted {features.Count} feature(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}