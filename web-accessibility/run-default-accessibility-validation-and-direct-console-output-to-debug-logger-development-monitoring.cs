// Run default accessibility validation and direct console output to a debug logger for development monitoring.

using System;
using System.Diagnostics;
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
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Output overall result
            Debug.WriteLine($"Accessibility validation success: {validationResult.Success}");

            // Output detailed rule errors
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    Debug.WriteLine($"Rule {ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                    {
                        Debug.WriteLine($"  Technique error: {techniqueResult.Error.ErrorMessage}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error: {ex.Message}");
        }
    }
}