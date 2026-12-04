// For supplied local HTML, compute percentage of warnings and write the metric to an XML file.

using System;
using System.IO;
using System.Xml;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string xmlReportPath = "validation_report.xml";

            // Ensure sample HTML file exists
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create the accessibility validator
            var validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Count warnings and errors
            int warningCount = 0;
            int errorCount = 0;

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                warningCount += ruleResult.Warnings.Count;
                errorCount += ruleResult.Errors.Count;
            }

            // Compute percentage of warnings
            double warningPercentage = 0.0;
            int totalIssues = warningCount + errorCount;
            if (totalIssues > 0)
            {
                warningPercentage = (double)warningCount * 100.0 / totalIssues;
            }

            // Build XML report
            var xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("Metrics");
            xmlDoc.AppendChild(root);

            XmlElement percentageElement = xmlDoc.CreateElement("WarningsPercentage");
            percentageElement.InnerText = warningPercentage.ToString("F2");
            root.AppendChild(percentageElement);

            // Save XML report
            xmlDoc.Save(xmlReportPath);

            Console.WriteLine($"Validation completed. Warnings: {warningCount}, Errors: {errorCount}");
            Console.WriteLine($"Warnings percentage: {warningPercentage:F2}%");
            Console.WriteLine($"Report saved to: {xmlReportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}