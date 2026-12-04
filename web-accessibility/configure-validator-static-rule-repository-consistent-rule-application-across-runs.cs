// Configure the validator to use a static rule repository for consistent rule application across runs.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML file
            string inputPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Initialize WebAccessibility and use a static rule repository
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Example: use WCAG 2.0 AA principle and a specific guideline
            Aspose.Html.Accessibility.Guideline guideline = webAccessibility.Rules.GetPrinciple("WCAG2AA").GetGuideline("1.1.1");

            // Create a validator with the static guideline and all validation levels
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Output validation results
            if (validationResult.Success)
            {
                Console.WriteLine("Validation succeeded. No accessibility issues found.");
            }
            else
            {
                Console.WriteLine("Validation failed. Details:");
                foreach (RuleValidationResult detail in validationResult.Details)
                {
                    Console.WriteLine($"Rule: {detail.Rule.Code} - {detail.Rule.Description}");
                    foreach (ITechniqueResult technique in detail.Errors)
                    {
                        Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }
                    foreach (ITechniqueResult technique in detail.Warnings)
                    {
                        Console.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}