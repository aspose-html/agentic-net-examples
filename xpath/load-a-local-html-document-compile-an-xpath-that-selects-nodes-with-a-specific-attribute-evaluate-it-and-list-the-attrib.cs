// Load a local HTML document, compile an XPath that selects nodes with a specific attribute, evaluate it, and list the attribute values in a CSV file.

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
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleContent = "<html><body>" +
                                       "<div data-id=\"1\">Item1</div>" +
                                       "<div data-id=\"2\">Item2</div>" +
                                       "<p>No attribute</p>" +
                                       "</body></html>";
                File.WriteAllText(htmlPath, sampleContent);
            }

            // Load the HTML document
            HTMLDocument doc = new HTMLDocument(htmlPath);

            // Compile and evaluate XPath to select nodes with a specific attribute
            string xpath = "//div[@data-id]";
            IXPathResult result = doc.Evaluate(xpath, doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            // Collect attribute values
            List<string> values = new List<string>();
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                Element element = node as Element;
                if (element != null)
                {
                    string attr = element.GetAttribute("data-id");
                    if (!string.IsNullOrEmpty(attr))
                    {
                        values.Add(attr);
                    }
                }
            }

            // Write values to CSV file
            string csvPath = "output.csv";
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("DataId");
                foreach (string v in values)
                {
                    writer.WriteLine(v);
                }
            }

            Console.WriteLine($"CSV file saved to {csvPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}