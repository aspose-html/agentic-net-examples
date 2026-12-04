// For supplied local HTML, compute percentage of failed rules and write the metric to a JSON file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "result.json";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Set up accessibility validator for all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Compute percentage of failed rules
            int totalRules = validationResult.Details.Count;
            int failedRules = 0;
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    failedRules++;
                }
            }

            double failedPercentage = totalRules > 0 ? (double)failedRules / totalRules * 100.0 : 0.0;

            // Prepare JSON metric
            var metric = new { FailedPercentage = failedPercentage };
            string json = JsonSerializer.Serialize(metric, new JsonSerializerOptions { WriteIndented = true });

            // Write metric to JSON file
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Validation completed. Failed rules: {failedRules}/{totalRules} ({failedPercentage:F2}%).");
            Console.WriteLine($"Metric written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}