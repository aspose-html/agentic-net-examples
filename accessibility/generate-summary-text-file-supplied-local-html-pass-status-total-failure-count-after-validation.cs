// For supplied local HTML, generate a summary text file containing pass status and total failure count after validation.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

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

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Determine pass status
            bool pass = validationResult.Success;

            // Count rule failures
            int failureCount = 0;
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    failureCount++;
                }
            }

            // Write summary to file
            string outputPath = "validation_summary.txt";
            string summary = $"Pass: {pass}{Environment.NewLine}FailureCount: {failureCount}";
            File.WriteAllText(outputPath, summary);

            Console.WriteLine("Validation completed. Summary written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}