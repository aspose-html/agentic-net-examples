// Load a local HTML document, compile an XPath selecting elements with a data-role attribute, evaluate it, and list the data-role values in a file.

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
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<div data-role=\"header\">Header</div>" +
                                    "<p data-role=\"content\">Content</p>" +
                                    "<span>No role</span>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Compile and evaluate XPath to select elements with a data-role attribute
            string xpath = "//*[@data-role]";
            IXPathResult result = doc.Evaluate(xpath, doc, null, XPathResultType.Any, null);

            // Collect data-role attribute values
            List<string> roles = new List<string>();
            Node node = result.IterateNext();
            while (node != null)
            {
                Element element = node as Element;
                if (element != null)
                {
                    string role = element.GetAttribute("data-role");
                    if (!string.IsNullOrEmpty(role))
                    {
                        roles.Add(role);
                    }
                }
                node = result.IterateNext();
            }

            // Write the collected values to a file
            string outputPath = "roles.txt";
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (string role in roles)
                {
                    writer.WriteLine(role);
                }
            }

            Console.WriteLine("Data-role values have been written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}