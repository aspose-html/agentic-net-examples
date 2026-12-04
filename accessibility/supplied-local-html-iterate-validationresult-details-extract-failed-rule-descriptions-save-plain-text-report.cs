// For supplied local HTML, iterate ValidationResult.Details, extract each failed rule description and save to a plain text report.

using System;
using System.IO;
using System.Text;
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
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare report
            StringBuilder reportBuilder = new StringBuilder();

            if (!validationResult.Success)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        // Append rule code and description
                        reportBuilder.AppendLine($"{ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                    }
                }
            }
            else
            {
                reportBuilder.AppendLine("Validation succeeded. No rule violations found.");
            }

            // Save report to plain text file
            string reportPath = "validation_report.txt";
            File.WriteAllText(reportPath, reportBuilder.ToString());

            Console.WriteLine($"Validation report saved to: {Path.GetFullPath(reportPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}