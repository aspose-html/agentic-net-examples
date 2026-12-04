// Load an HTML file, validate, iterate each RuleValidationResult, and for rules that failed, write Rule.Code and Description to failed_details.txt.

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
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // If validation failed, write failed rule details to a file
                if (!validationResult.Success)
                {
                    using (StreamWriter writer = new StreamWriter("failed_details.txt"))
                    {
                        foreach (RuleValidationResult ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                writer.WriteLine($"{ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                            }
                        }
                    }

                    Console.WriteLine("Validation completed. Failed rule details written to 'failed_details.txt'.");
                }
                else
                {
                    Console.WriteLine("Validation succeeded. No failed rules.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}