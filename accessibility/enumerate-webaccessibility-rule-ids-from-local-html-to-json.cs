// For supplied local HTML, enumerate rule IDs from WebAccessibility.Rules and generate a JSON array saved to ruleIds.json.

using System;
using System.Collections.Generic;
using System.IO;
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
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Create web accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect rule IDs
            List<string> ruleIds = new List<string>();
            foreach (RuleValidationResult detail in validationResult.Details)
            {
                if (detail?.Rule != null && !string.IsNullOrEmpty(detail.Rule.Code))
                {
                    ruleIds.Add(detail.Rule.Code);
                }
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(ruleIds, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string jsonPath = "ruleIds.json";
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Rule IDs have been saved to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}