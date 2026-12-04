// Generate a detailed validation report in JSON format and save it to a specified output directory.

using System;
using System.IO;
using System.Collections.Generic;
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
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Create HTML document from inline content
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create accessibility validator
                AccessibilityValidator validator = new WebAccessibility().CreateValidator();

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Build validation report DTO
                ValidationReport report = new ValidationReport
                {
                    Success = validationResult.Success,
                    Rules = new List<RuleReport>()
                };

                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    RuleReport ruleReport = new RuleReport
                    {
                        Code = ruleResult.Rule.Code,
                        Description = ruleResult.Rule.Description,
                        Success = ruleResult.Success,
                        Errors = new List<string>()
                    };

                    foreach (ITechniqueResult technique in ruleResult.Errors)
                    {
                        if (!technique.Success && technique.Error != null)
                        {
                            ruleReport.Errors.Add(technique.Error.ErrorMessage);
                        }
                    }

                    report.Rules.Add(ruleReport);
                }

                // Serialize report to JSON
                string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

                // Define output directory and file
                string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output");
                Directory.CreateDirectory(outputDirectory);
                string outputPath = Path.Combine(outputDirectory, "validation_report.json");

                // Save JSON report
                File.WriteAllText(outputPath, json);

                Console.WriteLine($"Validation report saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// DTO classes for JSON report
class ValidationReport
{
    public bool Success { get; set; }
    public List<RuleReport> Rules { get; set; }
}

class RuleReport
{
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Success { get; set; }
    public List<string> Errors { get; set; }
}