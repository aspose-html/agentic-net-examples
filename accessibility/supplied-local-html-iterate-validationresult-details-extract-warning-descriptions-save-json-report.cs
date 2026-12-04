// For supplied local HTML, iterate ValidationResult.Details, extract each warning description and save to a JSON report.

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
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create accessibility validator with all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect warning messages
            List<string> warningList = new List<string>();
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (ITechniqueResult techResult in ruleResult.Warnings)
                {
                    if (techResult != null && techResult.Error != null)
                    {
                        warningList.Add(techResult.Error.ErrorMessage);
                    }
                }
            }

            // Serialize warnings to JSON
            string json = JsonSerializer.Serialize(warningList, new JsonSerializerOptions { WriteIndented = true });
            string outputPath = "validation_warnings.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine("Accessibility validation completed. Warnings saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}