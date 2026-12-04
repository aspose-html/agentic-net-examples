// For supplied local HTML, calculate percentage of successful rules and write the percentage to an XML file.

using System;
using System.IO;
using System.Xml;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string htmlFilePath = Path.Combine(Path.GetTempPath(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            File.WriteAllText(htmlFilePath, htmlContent);

            // Load HTML document from file
            using (HTMLDocument document = new HTMLDocument(htmlFilePath))
            {
                // Create accessibility validator with all rules
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Validate the document
                ValidationResult validationResult = validator.Validate(document);

                // Calculate percentage of successful rules
                int totalRules = validationResult.Details.Count;
                int successfulRules = 0;
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (ruleResult.Success)
                    {
                        successfulRules++;
                    }
                }

                double successPercentage = totalRules > 0 ? (successfulRules * 100.0) / totalRules : 0.0;

                // Create XML document with the percentage
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("Result");
                xmlDoc.AppendChild(root);

                XmlElement percentElement = xmlDoc.CreateElement("SuccessPercentage");
                percentElement.InnerText = successPercentage.ToString("F2");
                root.AppendChild(percentElement);

                // Save XML to file
                string xmlOutputPath = Path.Combine(Path.GetTempPath(), "validation_result.xml");
                xmlDoc.Save(xmlOutputPath);

                Console.WriteLine("Validation completed. Success percentage: {0:F2}%", successPercentage);
                Console.WriteLine("Result saved to: " + xmlOutputPath);
            }

            // Clean up sample HTML file (optional)
            // File.Delete(htmlFilePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}