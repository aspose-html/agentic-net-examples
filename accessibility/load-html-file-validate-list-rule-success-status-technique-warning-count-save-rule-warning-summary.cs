// Load an HTML file, validate, list each rule's success status and technique warning count, and save to rule_warning_summary.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "rule_warning_summary.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare summary lines
            List<string> lines = new List<string>();
            lines.Add($"Validation Success: {validationResult.Success}");
            lines.Add("Rule Summary:");
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                string ruleCode = ruleResult.Rule != null ? ruleResult.Rule.Code : "Unknown";
                bool ruleSuccess = ruleResult.Success;
                int warningCount = ruleResult.Warnings != null ? ruleResult.Warnings.Count : 0;
                lines.Add($"{ruleCode}: Success={ruleSuccess}, Warnings={warningCount}");
            }

            // Write summary to file
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Accessibility validation summary written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}