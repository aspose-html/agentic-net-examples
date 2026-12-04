// Generate a localized HTML page by binding language‑specific strings from an XML resource file.

using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths
            string sourcePath = "template.html";
            string xmlPath = "strings.xml";
            string outputPath = "localized.html";
            string language = "en";

            // Create sample template if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<html><head><title>Sample</title></head><body><h1 id=\"title\"></h1><p id=\"greeting\"></p></body></html>";
                File.WriteAllText(sourcePath, sampleHtml, Encoding.UTF8);
            }

            // Create sample XML resource file if it does not exist
            if (!File.Exists(xmlPath))
            {
                string sampleXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<resources>
    <string name=""title"" lang=""en"">Hello World</string>
    <string name=""title"" lang=""fr"">Bonjour le monde</string>
    <string name=""greeting"" lang=""en"">Welcome to our site.</string>
    <string name=""greeting"" lang=""fr"">Bienvenue sur notre site.</string>
</resources>";
                File.WriteAllText(xmlPath, sampleXml, Encoding.UTF8);
            }

            // Load language‑specific strings from XML
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);
            XmlNodeList nodes = xmlDoc.SelectNodes("//string[@lang='" + language + "']");
            Dictionary<string, string> strings = new Dictionary<string, string>();
            foreach (XmlNode node in nodes)
            {
                if (node.Attributes != null && node.Attributes["name"] != null)
                {
                    string key = node.Attributes["name"].Value;
                    string value = node.InnerText;
                    strings[key] = value;
                }
            }

            // Load HTML template content
            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("utf-8"));
            // Create HTMLDocument from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Bind strings to elements by ID
            foreach (KeyValuePair<string, string> pair in strings)
            {
                var element = document.GetElementById(pair.Key) as HTMLElement;
                if (element != null)
                {
                    element.TextContent = pair.Value;
                }
            }

            // Save the localized HTML page
            document.Save(outputPath);
            Console.WriteLine("Localized HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}