// Create a validator using ValidationBuilder.All, validate the HTMLDocument, and generate an XML file containing each violation"s rule ID and description.

using System;
using System.Xml;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src='missing.png'></body></html>";

            // Load HTML document from string
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create validator with all rules
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Build XML report
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("ValidationReport");
                xmlDoc.AppendChild(root);

                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        XmlElement violation = xmlDoc.CreateElement("Violation");

                        XmlElement ruleId = xmlDoc.CreateElement("RuleId");
                        ruleId.InnerText = ruleResult.Rule.Code;
                        violation.AppendChild(ruleId);

                        XmlElement description = xmlDoc.CreateElement("Description");
                        description.InnerText = ruleResult.Rule.Description;
                        violation.AppendChild(description);

                        root.AppendChild(violation);
                    }
                }

                // Save XML report to file
                string outputPath = "validation_report.xml";
                xmlDoc.Save(outputPath);
                Console.WriteLine("Validation report saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}