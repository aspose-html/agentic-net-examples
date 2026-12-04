// For supplied local HTML, group errors by Target.TargetType, count each group, and save results as JSON.

using System;
using System.Collections.Generic;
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
            // Input HTML file path
            string htmlPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Create the accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Group errors by Target.TargetType and count them
            Dictionary<TargetTypes, int> errorGroups = new Dictionary<TargetTypes, int>();

            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (ITechniqueResult technique in ruleResult.Errors)
                {
                    TargetTypes type = technique.Error.Target.TargetType;
                    if (errorGroups.ContainsKey(type))
                    {
                        errorGroups[type] = errorGroups[type] + 1;
                    }
                    else
                    {
                        errorGroups[type] = 1;
                    }
                }
            }

            // Prepare a serializable dictionary with string keys
            var serializable = new Dictionary<string, int>();
            foreach (var kvp in errorGroups)
            {
                serializable[kvp.Key.ToString()] = kvp.Value;
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(serializable, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON report
            string jsonPath = "validation_report.json";
            File.WriteAllText(jsonPath, json);

            Console.WriteLine("Validation report saved to " + jsonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}