// Load an HTMLDocument, use the default validator, and write a report of total violations and the top five rule IDs to top5.txt.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create default accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Calculate total violations and per‑rule counts
            int totalViolations = 0;
            Dictionary<string, int> ruleViolationCounts = new Dictionary<string, int>();

            if (validationResult.Details != null)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    int ruleViolations = 0;

                    if (ruleResult.Errors != null)
                        ruleViolations += ruleResult.Errors.Count;

                    if (ruleResult.Warnings != null)
                        ruleViolations += ruleResult.Warnings.Count;

                    totalViolations += ruleViolations;

                    string ruleId = ruleResult.Rule.Code;
                    ruleViolationCounts[ruleId] = ruleViolations;
                }
            }

            // Get top five rule IDs by violation count
            IEnumerable<KeyValuePair<string, int>> topFive = Enumerable.Take(
                Enumerable.OrderByDescending(ruleViolationCounts, kvp => kvp.Value), 5);

            // Build report
            string report = "Total Violations: " + totalViolations + Environment.NewLine +
                            "Top 5 Rule IDs:" + Environment.NewLine;

            foreach (KeyValuePair<string, int> kvp in topFive)
            {
                report += kvp.Key + " (Violations: " + kvp.Value + ")" + Environment.NewLine;
            }

            // Write report to file
            File.WriteAllText("top5.txt", report);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}