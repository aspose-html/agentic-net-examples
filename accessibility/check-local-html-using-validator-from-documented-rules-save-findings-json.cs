// Check supplied local HTML with a validator created from a supplied list of documented rules and save the findings as JSON.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>");
            }

            // Create accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Build JSON report
            var report = new Dictionary<string, object>();
            report["Success"] = validationResult.Success;

            var rulesList = new List<object>();
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                var ruleDict = new Dictionary<string, object>();
                ruleDict["Code"] = ruleResult.Rule.Code;
                ruleDict["Description"] = ruleResult.Rule.Description;
                ruleDict["Success"] = ruleResult.Success;

                var errorsList = new List<object>();
                foreach (ITechniqueResult technique in ruleResult.Errors)
                {
                    var error = technique.Error;
                    var errDict = new Dictionary<string, object>();
                    errDict["Message"] = error.ErrorMessage;
                    errDict["Target"] = error.Target;
                    errDict["ErrorType"] = error.ErrorTypeName;
                    errorsList.Add(errDict);
                }
                ruleDict["Errors"] = errorsList;
                rulesList.Add(ruleDict);
            }
            report["Rules"] = rulesList;

            // Serialize to JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            string outputPath = "validation_report.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Validation report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}