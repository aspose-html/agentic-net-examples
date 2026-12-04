// For supplied local HTML, retrieve all rule codes for guideline "1.2" and save as comma-separated list to RuleCodesGuideline1_2.txt.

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
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Find the guideline with code "1.2"
            Aspose.Html.Accessibility.Guideline targetGuideline = null;
            foreach (Aspose.Html.Accessibility.Principle principle in webAccessibility.Rules.GetPrinciples())
            {
                Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.2");
                if (guideline != null)
                {
                    targetGuideline = guideline;
                    break;
                }
            }

            List<string> ruleCodes = new List<string>();

            if (targetGuideline != null)
            {
                // Create a validator for the specific guideline
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(targetGuideline, Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Collect rule codes from validation results
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success && ruleResult.Rule != null && !string.IsNullOrEmpty(ruleResult.Rule.Code))
                    {
                        ruleCodes.Add(ruleResult.Rule.Code);
                    }
                }
            }

            // Prepare output string (comma‑separated)
            string output = string.Join(",", ruleCodes);

            // Save to file
            string outputPath = "RuleCodesGuideline1_2.txt";
            File.WriteAllText(outputPath, output);

            Console.WriteLine("Rule codes for guideline \"1.2\" have been saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}