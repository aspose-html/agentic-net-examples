// For supplied local HTML, produce a JSON report listing each rule code and its warning count.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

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
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);
            ValidationResult validationResult = validator.Validate(document);

            // Build report
            List<Dictionary<string, object>> report = new List<Dictionary<string, object>>();
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                string code = ruleResult.Rule.Code;
                int warningCount = ruleResult.Warnings != null ? ruleResult.Warnings.Count : 0;

                Dictionary<string, object> entry = new Dictionary<string, object>();
                entry["code"] = code;
                entry["warningCount"] = warningCount;
                report.Add(entry);
            }

            // Serialize to JSON
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(report, options);
            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}