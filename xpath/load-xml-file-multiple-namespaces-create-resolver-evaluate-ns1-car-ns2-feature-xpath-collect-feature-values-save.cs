// Load an XML file with multiple namespaces, create resolver, evaluate "//ns1:Car/ns2:Feature" XPath, collect feature values, and save.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XML with namespaces
            string xmlPath = "sample.xml";
            if (!File.Exists(xmlPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<ns1:Cars xmlns:ns1=""http://example.com/ns1"" xmlns:ns2=""http://example.com/ns2"">
  <ns1:Car>
    <ns2:Feature>Air Conditioning</ns2:Feature>
    <ns2:Feature>Sunroof</ns2:Feature>
  </ns1:Car>
  <ns1:Car>
    <ns2:Feature>Leather Seats</ns2:Feature>
  </ns1:Car>
</ns1:Cars>";
                File.WriteAllText(xmlPath, sampleXml);
            }

            // Load the XML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(xmlPath);

            // Evaluate XPath with namespaces
            IXPathResult xpathResult = doc.Evaluate(
                "//ns1:Car/ns2:Feature",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect feature values
            List<string> features = new List<string>();
            Aspose.Html.Dom.Node featureNode;
            while ((featureNode = xpathResult.IterateNext()) != null)
            {
                if (!string.IsNullOrWhiteSpace(featureNode.TextContent))
                {
                    features.Add(featureNode.TextContent.Trim());
                }
            }

            // Build simple HTML output
            string htmlContent = "<!DOCTYPE html><html><head><title>Features</title></head><body>"
                               + "<h1>Car Features</h1><ul>"
                               + string.Join("", features.Select(f => $"<li>{f}</li>"))
                               + "</ul></body></html>";

            // Create a new HTML document from the generated HTML string
            Aspose.Html.HTMLDocument outDoc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Save the result
            string outputPath = "features.html";
            outDoc.Save(outputPath);

            Console.WriteLine($"Feature extraction completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}