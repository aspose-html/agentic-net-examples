// For supplied local HTML, list each rule code, description, and success, and save the list as JSON.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

public class RuleInfo
{
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Success { get; set; }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Input HTML file path
            string inputHtmlPath = "sample.html";
            // Output JSON file path
            string outputJsonPath = "validation_results.json";

            // Ensure sample HTML file exists
            if (!File.Exists(inputHtmlPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputHtmlPath, sampleContent);
            }

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect rule results
            System.Collections.Generic.List<RuleInfo> ruleResults = new System.Collections.Generic.List<RuleInfo>();

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
            {
                RuleInfo info = new RuleInfo
                {
                    Code = detail.Rule.Code,
                    Description = detail.Rule.Description,
                    Success = detail.Success
                };
                ruleResults.Add(info);
            }

            // Serialize to JSON
            string json = System.Text.Json.JsonSerializer.Serialize(ruleResults, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            System.IO.File.WriteAllText(outputJsonPath, json);

            Console.WriteLine("Accessibility validation completed. Results saved to: " + outputJsonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}