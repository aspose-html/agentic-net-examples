// For supplied local HTML, iterate over ValidationResult messages, extract unique rule IDs, and write the distinct IDs to uniqueRules.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file (if it does not exist)
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document from the file path
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create WebAccessibility and validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect distinct rule IDs from failed rule results
            HashSet<string> uniqueRuleIds = new HashSet<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success && ruleResult.Rule != null)
                {
                    uniqueRuleIds.Add(ruleResult.Rule.Code);
                }
            }

            // Write distinct rule IDs to a text file
            string outputPath = "uniqueRules.txt";
            File.WriteAllLines(outputPath, uniqueRuleIds);

            Console.WriteLine($"Validation completed. Unique rule IDs written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}