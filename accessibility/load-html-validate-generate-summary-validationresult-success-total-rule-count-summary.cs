// Load an HTML document, validate, generate a plain-text summary of ValidationResult.Success and total rule count, and write to summary.txt.

using System;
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
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";

            // Load HTML document from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Prepare summary
            bool success = validationResult.Success;
            int totalRules = validationResult.Details != null ? validationResult.Details.Count : 0;
            string summary = $"Success: {success}, Total Rules: {totalRules}";

            // Write summary to file
            File.WriteAllText("summary.txt", summary);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}