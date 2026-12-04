// Load HTML markup, create a validator for default rules, and produce a plain-text file summarizing total violations and rule count.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML markup
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1><img src=\"missing.png\" alt=\"\"></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with default (all) rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Summarize results
            int ruleCount = validationResult.Details != null ? validationResult.Details.Count : 0;
            int totalViolations = 0;

            if (validationResult.Details != null)
            {
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (ruleResult.Errors != null)
                    {
                        totalViolations += ruleResult.Errors.Count;
                    }
                }
            }

            string report = $"Total Rules: {ruleCount}{Environment.NewLine}Total Violations: {totalViolations}{Environment.NewLine}";

            // Write plain‑text report to file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "validation_report.txt");
            File.WriteAllText(outputPath, report);

            Console.WriteLine($"Validation completed. Report saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}