// Load HTML from a Stream object into the validator to support network or memory‑based sources.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>";
            byte[] htmlBytes = Encoding.UTF8.GetBytes(html);
            using (MemoryStream htmlStream = new MemoryStream(htmlBytes))
            {
                // Load HTML from stream
                HTMLDocument document = new HTMLDocument(htmlStream, "about:blank");

                // Create validator
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Validate document
                ValidationResult result = validator.Validate(document);
                Console.WriteLine("Validation Success: " + result.Success);

                // Output details
                foreach (RuleValidationResult ruleResult in result.Details)
                {
                    Console.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description} - Success: {ruleResult.Success}");
                    foreach (ITechniqueResult error in ruleResult.Errors)
                    {
                        Console.WriteLine($"  Error: {error.Error.ErrorMessage}");
                    }
                    foreach (ITechniqueResult warning in ruleResult.Warnings)
                    {
                        Console.WriteLine($"  Warning: {warning.Error.ErrorMessage}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}