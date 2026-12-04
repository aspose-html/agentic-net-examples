// For supplied local HTML, iterate technique results and write each ErrorTypeName to a JSON array.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string jsonPath = "errors.json";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect ErrorTypeName values
            List<string> errorNames = new List<string>();
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (ITechniqueResult technique in ruleResult.Errors)
                {
                    IError error = technique.Error;
                    if (error != null && !string.IsNullOrEmpty(error.ErrorTypeName))
                    {
                        errorNames.Add(error.ErrorTypeName);
                    }
                }
            }

            // Serialize to JSON array and write to file
            string json = JsonSerializer.Serialize(errorNames);
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Accessibility validation completed. Errors written to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}