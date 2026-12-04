// For supplied local HTML, iterate ValidationResult.Details, count warnings, and write the warning count to an XML file.

using System;
using System.IO;
using System.Xml;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlFilePath = "sample.html";
            if (!File.Exists(htmlFilePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlFilePath, sampleHtml);
            }

            // Load HTML document
            using (HTMLDocument document = new HTMLDocument(htmlFilePath))
            {
                // Create accessibility validator with all rules
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Count warnings
                int warningCount = 0;
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (ruleResult.Warnings != null)
                    {
                        warningCount += ruleResult.Warnings.Count;
                    }
                }

                // Create XML report
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("Report");
                xmlDoc.AppendChild(root);
                XmlElement warningsElement = xmlDoc.CreateElement("Warnings");
                warningsElement.InnerText = warningCount.ToString();
                root.AppendChild(warningsElement);

                // Save XML report
                string xmlReportPath = "report.xml";
                xmlDoc.Save(xmlReportPath);

                Console.WriteLine("Validation completed. Warning count: " + warningCount);
                Console.WriteLine("Report saved to: " + xmlReportPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}