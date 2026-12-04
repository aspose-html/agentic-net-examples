// Apply attribute binding to set the href attribute of anchor tags from XML link data.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string htmlInputPath = "sample.html";
            string htmlOutputPath = "result.html";
            string xmlPath = "links.xml";

            // Create sample HTML file if it does not exist
            if (!File.Exists(htmlInputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Visit our pages:</p>
<a id=""link1"">First</a><br/>
<a id=""link2"">Second</a><br/>
<a id=""link3"">Third</a>
</body>
</html>";
                File.WriteAllText(htmlInputPath, sampleHtml);
            }

            // Create sample XML file if it does not exist
            if (!File.Exists(xmlPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<links>
    <link id=""link1"" href=""https://example.com/first"" />
    <link id=""link2"" href=""https://example.com/second"" />
    <link id=""link3"" href=""https://example.com/third"" />
</links>";
                File.WriteAllText(xmlPath, sampleXml);
            }

            // Load XML document
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlInputPath);

            // Get all anchor elements
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
            for (int i = 0; i < anchors.Length; i++)
            {
                Aspose.Html.Dom.Element anchor = anchors[i] as Aspose.Html.Dom.Element;
                if (anchor == null)
                    continue;

                string id = anchor.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                    continue;

                // Find matching link in XML
                XmlNode xmlLink = xmlDoc.SelectSingleNode($"/links/link[@id='{id}']");
                if (xmlLink != null && xmlLink.Attributes != null)
                {
                    string href = xmlLink.Attributes["href"]?.Value;
                    if (!string.IsNullOrEmpty(href))
                    {
                        anchor.SetAttribute("href", href);
                    }
                }
            }

            // Save the modified HTML
            document.Save(htmlOutputPath);
            Console.WriteLine($"Modified HTML saved to '{htmlOutputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}