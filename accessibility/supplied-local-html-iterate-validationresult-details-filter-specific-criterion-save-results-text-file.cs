// For supplied local HTML, iterate ValidationResult.Details, filter for a specific criterion and save the results as a text file.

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
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect filtered validation messages
            List<string> messages = new List<string>();
            if (!validationResult.Success)
            {
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    // Example filter: only include rules that failed
                    if (!ruleResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            string errorMessage = techResult.Error.ErrorMessage;
                            messages.Add($"Rule: {ruleResult.Rule.Code} - {errorMessage}");
                        }
                    }
                }
            }

            // Save results to a text file
            string outputPath = "validation_report.txt";
            File.WriteAllLines(outputPath, messages);

            Console.WriteLine("Validation completed. Report saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}