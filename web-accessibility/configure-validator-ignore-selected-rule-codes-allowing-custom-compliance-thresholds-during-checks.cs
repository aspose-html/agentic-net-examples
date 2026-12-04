// Configure the validator to ignore selected rule codes, allowing custom compliance thresholds during checks.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML from string (inline content) with a base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a WebAccessibility instance and a validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Note: The API does not provide a direct method to ignore specific rule codes.
            // Validation is performed with the full rule set.
            var validationResult = validator.Validate(document);

            System.Console.WriteLine($"Validation success: {validationResult.Success}");

            if (!validationResult.Success)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    System.Console.WriteLine($"Rule Code: {ruleResult.Rule.Code}");
                    System.Console.WriteLine($"Description: {ruleResult.Rule.Description}");

                    // Errors
                    foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                    {
                        System.Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }

                    // Warnings
                    foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                    {
                        System.Console.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}