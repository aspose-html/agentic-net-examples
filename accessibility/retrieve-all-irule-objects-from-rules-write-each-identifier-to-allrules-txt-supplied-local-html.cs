// For supplied local HTML, retrieve all IRule objects from Rules, and write each rule"s identifier to allRules.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file (create a minimal sample if it does not exist)
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>");
            }

            // Initialize accessibility validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect rule identifiers
            var ruleIds = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                Aspose.Html.Accessibility.IRule rule = ruleResult.Rule;
                if (rule != null)
                {
                    ruleIds.Add(rule.Code);
                }
            }

            // Write identifiers to output file
            string outputPath = "allRules.txt";
            File.WriteAllLines(outputPath, ruleIds);
            Console.WriteLine($"Successfully wrote {ruleIds.Count} rule identifiers to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}