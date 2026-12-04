// For supplied local HTML, extract each RuleValidationResult warning description and save the collection to an XML file.

using System;
using System.IO;
using System.Collections.Generic;
using System.Xml;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string htmlFilePath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
            File.WriteAllText(htmlFilePath, htmlContent);

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlFilePath);

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect warning descriptions
            var warningMessages = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Warnings)
                    {
                        if (techResult != null && techResult.Error != null)
                        {
                            warningMessages.Add(techResult.Error.ErrorMessage);
                        }
                    }
                }
            }

            // Build XML document
            var xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("Warnings");
            xmlDoc.AppendChild(root);
            foreach (string msg in warningMessages)
            {
                XmlElement warningElem = xmlDoc.CreateElement("Warning");
                warningElem.InnerText = msg;
                root.AppendChild(warningElem);
            }

            // Save XML to file
            string xmlOutputPath = "warnings.xml";
            xmlDoc.Save(xmlOutputPath);

            Console.WriteLine("Validation warnings saved to: " + xmlOutputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}