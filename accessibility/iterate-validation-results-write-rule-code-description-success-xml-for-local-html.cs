// For supplied local HTML, iterate validation results and write rule code, description, and success to an XML file.

using System;
using System.IO;
using System.Xml;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Output XML report path
            string outputPath = "validation_report.xml";

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create validator with all rules
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Build XML report
                System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
                System.Xml.XmlElement root = xmlDoc.CreateElement("ValidationReport");
                xmlDoc.AppendChild(root);

                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    System.Xml.XmlElement ruleElement = xmlDoc.CreateElement("Rule");
                    ruleElement.SetAttribute("Code", ruleResult.Rule.Code);
                    ruleElement.SetAttribute("Description", ruleResult.Rule.Description);
                    ruleElement.SetAttribute("Success", ruleResult.Success.ToString());
                    root.AppendChild(ruleElement);
                }

                // Save XML to file
                xmlDoc.Save(outputPath);
                System.Console.WriteLine("Validation report saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}