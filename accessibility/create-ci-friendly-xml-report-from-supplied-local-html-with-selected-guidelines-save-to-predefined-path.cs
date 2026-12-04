// For supplied local HTML, create a CI-friendly XML report with selected guidelines and save to a predefined path.

using System;
using System.IO;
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
            // Define input and output paths
            string inputHtmlPath = "sample.html";
            string outputReportPath = "validation_report.xml";

            // Ensure sample HTML file exists
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Create a validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Build XML report
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("ValidationReport");
            xmlDoc.AppendChild(root);

            // Overall success attribute
            root.SetAttribute("Success", validationResult.Success.ToString());

            // Iterate over rule details
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                XmlElement ruleElem = xmlDoc.CreateElement("Rule");
                ruleElem.SetAttribute("Code", ruleResult.Rule.Code);
                ruleElem.SetAttribute("Description", ruleResult.Rule.Description);
                ruleElem.SetAttribute("Success", ruleResult.Success.ToString());

                // Errors
                foreach (ITechniqueResult technique in ruleResult.Errors)
                {
                    XmlElement errorElem = xmlDoc.CreateElement("Error");
                    errorElem.InnerText = technique.Error.ErrorMessage;
                    ruleElem.AppendChild(errorElem);
                }

                // Warnings (optional)
                foreach (ITechniqueResult technique in ruleResult.Warnings)
                {
                    XmlElement warningElem = xmlDoc.CreateElement("Warning");
                    warningElem.InnerText = technique.Error.ErrorMessage;
                    ruleElem.AppendChild(warningElem);
                }

                root.AppendChild(ruleElem);
            }

            // Save the XML report
            xmlDoc.Save(outputReportPath);
            Console.WriteLine($"Validation report saved to '{outputReportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}