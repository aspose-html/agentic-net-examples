// Load HTML markup, create a validator using default rules, and generate a summary file listing the number of violations per rule ID.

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
            // Sample HTML markup (inline content)
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src='missing.png'></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with default (all) rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Prepare summary of violations per rule code
            var ruleViolations = new Dictionary<string, int>();

            if (!validationResult.Success)
            {
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    int count = 0;
                    if (ruleResult.Errors != null)
                        count += ruleResult.Errors.Count;
                    if (ruleResult.Warnings != null)
                        count += ruleResult.Warnings.Count;

                    string ruleCode = ruleResult.Rule != null ? ruleResult.Rule.Code : "Unknown";
                    ruleViolations[ruleCode] = count;
                }
            }

            // Write summary to a file
            string summaryPath = "validation_summary.txt";
            var lines = new List<string>();
            foreach (var kvp in ruleViolations)
            {
                lines.Add($"{kvp.Key}: {kvp.Value}");
            }
            File.WriteAllLines(summaryPath, lines);

            Console.WriteLine($"Validation summary written to '{summaryPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}