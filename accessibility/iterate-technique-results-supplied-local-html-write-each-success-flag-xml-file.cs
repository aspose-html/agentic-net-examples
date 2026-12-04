// For supplied local HTML, iterate technique results and write each Success flag to an XML file.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string htmlPath = "sample.html";
            string xmlPath = "validation_results.xml";

            // Ensure sample HTML exists
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create accessibility validator
            var validator = new Aspose.Html.Accessibility.WebAccessibility()
                .CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);

            // Write Success flags to XML
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = System.Text.Encoding.UTF8
            };

            using (XmlWriter writer = XmlWriter.Create(xmlPath, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Results");

                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in result.Details)
                {
                    writer.WriteStartElement("Result");
                    writer.WriteAttributeString("Success", ruleResult.Success.ToString().ToLower());
                    writer.WriteEndElement(); // Result
                }

                writer.WriteEndElement(); // Results
                writer.WriteEndDocument();
            }

            Console.WriteLine("Validation results written to: " + xmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}