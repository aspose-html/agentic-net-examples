// Create a validator for a list containing two IRule objects, validate the HTMLDocument, and output the combined rule IDs to combined.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML from string (inline content)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Validate the document
            ValidationResult validationResult = validator.Validate(document);

            // Collect the first two rule IDs (codes)
            List<string> ruleIds = new List<string>();
            int collected = 0;
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                if (ruleResult.Rule != null)
                {
                    ruleIds.Add(ruleResult.Rule.Code);
                    collected++;
                    if (collected >= 2)
                        break;
                }
            }

            // Combine rule IDs and write to file
            string combined = string.Join(",", ruleIds);
            File.WriteAllText("combined.txt", combined);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}