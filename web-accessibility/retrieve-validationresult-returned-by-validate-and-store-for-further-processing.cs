// Retrieve the ValidationResult returned by Validate and store it for further processing.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
            // Load HTML document from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Initialize WebAccessibility and create a validator for all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation and store the result
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Process validation result
            if (!validationResult.Success)
            {
                Console.WriteLine("Validation failed. Details:");
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                {
                    Console.WriteLine($"Rule: {detail.Rule.Code} - {detail.Rule.Description}");
                    foreach (var technique in detail.Errors)
                    {
                        Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }
                    foreach (var technique in detail.Warnings)
                    {
                        Console.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Validation succeeded.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}