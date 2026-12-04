// For supplied local HTML, iterate validation results and write rule code, description, and success to a JSON file.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class ValidationInfo
{
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Success { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "validation_report.json";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load the HTML document from the file path
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Prepare list for JSON serialization
            List<ValidationInfo> report = new List<ValidationInfo>();

            // Iterate over each rule validation result
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                ValidationInfo info = new ValidationInfo
                {
                    Code = ruleResult.Rule.Code,
                    Description = ruleResult.Rule.Description,
                    Success = ruleResult.Success
                };
                report.Add(info);
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(outputPath, json);

            Console.WriteLine("Validation report saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}