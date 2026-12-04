// Load HTML from a string, create a validator for a list containing a specific rule, validate, and output failures to failures.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Header</h1></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Initialize accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Obtain a specific principle and guideline (example codes)
            var principle = webAccessibility.Rules.GetPrinciple("WCAG2AA");
            var guideline = principle.GetGuideline("1.1");

            // Create validator for the selected guideline with all validation levels
            var validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Write failures to a text file
            using (var writer = new StreamWriter("failures.txt"))
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (var techniqueResult in ruleResult.Errors)
                        {
                            writer.WriteLine($"Rule Code: {ruleResult.Rule.Code}");
                            writer.WriteLine($"Rule Description: {ruleResult.Rule.Description}");
                            writer.WriteLine($"Error Message: {techniqueResult.Error.ErrorMessage}");
                            writer.WriteLine();
                        }
                    }
                }
            }

            Console.WriteLine("Validation completed. Failures written to failures.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}