// For supplied local HTML, generate a summary JSON file containing pass status and total warning count after validation.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform accessibility validation
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);
            ValidationResult validationResult = validator.Validate(document);

            // Determine pass status and total warning count
            bool pass = validationResult.Success;
            int totalWarnings = 0;
            foreach (var ruleResult in validationResult.Details)
            {
                if (ruleResult.Warnings != null)
                {
                    totalWarnings += ruleResult.Warnings.Count;
                }
            }

            // Create summary JSON
            var summary = new { pass = pass, totalWarnings = totalWarnings };
            string json = JsonSerializer.Serialize(summary);
            string outputPath = "validation_summary.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine("Validation summary written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}