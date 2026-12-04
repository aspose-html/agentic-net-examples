// For supplied local HTML, summarize each rule code with its warning count and save the summary as JSON.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class SummaryItem
{
    public string RuleCode { get; set; }
    public int WarningCount { get; set; }
}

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Validate document
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare summary list
            List<SummaryItem> summary = new List<SummaryItem>();

            if (!validationResult.Success)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    string code = ruleResult.Rule != null ? ruleResult.Rule.Code : "Unknown";
                    int warningCount = ruleResult.Warnings != null ? ruleResult.Warnings.Count : 0;
                    summary.Add(new SummaryItem { RuleCode = code, WarningCount = warningCount });
                }
            }

            // Serialize summary to JSON
            string json = System.Text.Json.JsonSerializer.Serialize(summary, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string jsonPath = "accessibility_summary.json";
            File.WriteAllText(jsonPath, json);

            Console.WriteLine("Accessibility summary saved to: " + jsonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}