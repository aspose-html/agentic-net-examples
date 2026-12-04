// For supplied local HTML, list each rule code with its success status and save the list as Text.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path (local)
            string inputPath = "sample.html";

            // Ensure the sample HTML file exists; create a minimal one if needed
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare report lines
            List<string> reportLines = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
            {
                string line = $"{detail.Rule.Code}: {(detail.Success ? "Success" : "Failure")}";
                reportLines.Add(line);
            }

            // Save the report as plain text
            string outputPath = "validation_report.txt";
            File.WriteAllLines(outputPath, reportLines);

            Console.WriteLine($"Accessibility validation report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}