// Load an HTML file, validate, list each rule's code, description, and success status, and save to rule_report.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect report lines
            List<string> reportLines = new List<string>();
            reportLines.Add("Accessibility Validation Report");
            reportLines.Add($"Overall Success: {validationResult.Success}");
            reportLines.Add("--------------------------------------------------");

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                string line = $"Code: {ruleResult.Rule.Code}, Description: {ruleResult.Rule.Description}, Success: {ruleResult.Success}";
                reportLines.Add(line);
            }

            // Save report to file
            string outputPath = "rule_report.txt";
            File.WriteAllLines(outputPath, reportLines);

            Console.WriteLine($"Validation completed. Report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}