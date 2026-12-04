// For supplied local HTML, iterate ValidationResult.Details, count failed rules, and write the failure count to a text file.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Create the accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Count failed rules
            int failureCount = 0;
            if (!validationResult.Success)
            {
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        failureCount++;
                    }
                }
            }

            // Write the failure count to a text file
            string outputPath = "validation_failures.txt";
            File.WriteAllText(outputPath, failureCount.ToString());

            Console.WriteLine($"Validation completed. Failed rules count: {failureCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}