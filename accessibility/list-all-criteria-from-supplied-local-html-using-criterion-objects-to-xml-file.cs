// For supplied local HTML, use Criterion objects to list all criteria for a guideline and write them to an XML file.

using System;
using System.IO;
using System.Xml;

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
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Initialize accessibility engine
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

                // Get a principle (example: WCAG2.0)
                Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("WCAG2.0");

                // Get a guideline within the principle (example: 1.1)
                Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.1");

                // Prepare XML writer
                string xmlOutputPath = "criteria.xml";
                using (XmlWriter writer = XmlWriter.Create(xmlOutputPath, new XmlWriterSettings { Indent = true }))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("Guidelines");

                    // Write guideline information
                    Console.WriteLine("{0}:{1}", guideline.Code, guideline.Description);
                    writer.WriteStartElement("Guideline");
                    writer.WriteAttributeString("Code", guideline.Code);
                    writer.WriteAttributeString("Description", guideline.Description);
                    writer.WriteEndElement(); // Guideline

                    writer.WriteEndElement(); // Guidelines
                    writer.WriteEndDocument();
                }

                Console.WriteLine("Guideline information has been written to '{0}'.", xmlOutputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}