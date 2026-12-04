// Load HTML content from a string variable into the validator for in‑memory validation scenarios.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // HTML content to validate
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            string baseUri = "about:blank";

            // Load HTML into a document (in‑memory)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Output basic result
            System.Console.WriteLine($"Validation Success: {validationResult.Success}");

            // Output details for each rule
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                System.Console.WriteLine($"Rule {ruleResult.Rule.Code}: {(ruleResult.Success ? "Pass" : "Fail")}");

                // Errors (if any)
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                {
                    System.Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                }

                // Warnings (if any)
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                {
                    System.Console.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}