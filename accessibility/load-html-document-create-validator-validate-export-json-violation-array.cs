// Load an HTMLDocument, create a validator with ValidationBuilder.All, validate, and export a JSON file containing an array of violation objects.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect violations
            var violations = new List<Violation>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                {
                    violations.Add(new Violation
                    {
                        RuleCode = ruleResult.Rule.Code,
                        RuleDescription = ruleResult.Rule.Description,
                        Message = technique.Error.ErrorMessage,
                        Target = technique.Error.Target?.ToString()
                    });
                }
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                {
                    violations.Add(new Violation
                    {
                        RuleCode = ruleResult.Rule.Code,
                        RuleDescription = ruleResult.Rule.Description,
                        Message = technique.Error.ErrorMessage,
                        Target = technique.Error.Target?.ToString()
                    });
                }
            }

            // Serialize violations to JSON
            string jsonPath = "validation_report.json";
            string json = JsonSerializer.Serialize(violations, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Validation completed. Report saved to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // Simple DTO for JSON output
    private class Violation
    {
        public string RuleCode { get; set; }
        public string RuleDescription { get; set; }
        public string Message { get; set; }
        public string Target { get; set; }
    }
}