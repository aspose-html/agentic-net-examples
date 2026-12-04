// For supplied local HTML, retrieve all rule codes for principle "1" and save as comma-separated list to RuleCodesPrinciple1.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path (create a minimal file if it does not exist)
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect rule codes (distinct)
            HashSet<string> ruleCodes = new HashSet<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (ruleResult.Rule != null && !string.IsNullOrEmpty(ruleResult.Rule.Code))
                {
                    ruleCodes.Add(ruleResult.Rule.Code);
                }
            }

            // Save as comma‑separated list
            string outputPath = "RuleCodesPrinciple1.txt";
            string outputContent = string.Join(",", ruleCodes);
            File.WriteAllText(outputPath, outputContent);

            Console.WriteLine("Rule codes saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}