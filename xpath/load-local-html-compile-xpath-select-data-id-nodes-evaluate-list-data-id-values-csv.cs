// Load a local HTML document, compile an XPath selecting nodes with a data-id attribute, evaluate it, and list the data-id values in a CSV file.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "data_ids.csv";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<div data-id=\"1\">Item 1</div>" +
                                    "<span data-id=\"2\">Item 2</span>" +
                                    "<p>No data-id here</p>" +
                                    "<a href=\"#\" data-id=\"3\">Link</a>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Compile and evaluate XPath to select nodes with a data-id attribute
            string xpathExpression = "//*[@data-id]";
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                xpathExpression,
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect data-id values
            List<string> dataIds = new List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string dataId = element.GetAttribute("data-id");
                    if (!string.IsNullOrEmpty(dataId))
                    {
                        dataIds.Add(dataId);
                    }
                }
            }

            // Write the data-id values to a CSV file (single column)
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputPath, false))
            {
                // Optional header
                writer.WriteLine("DataId");
                foreach (string id in dataIds)
                {
                    writer.WriteLine(id);
                }
            }

            Console.WriteLine($"Extracted {dataIds.Count} data-id values to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}