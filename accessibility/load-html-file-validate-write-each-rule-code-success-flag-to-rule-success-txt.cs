// Load an HTML file, validate, write each rule's code and success flag separated by a colon to rule_success.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "rule_success.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect rule code and success flag
            List<string> lines = new List<string>();
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                string line = ruleResult.Rule.Code + ":" + ruleResult.Success;
                lines.Add(line);
            }

            // Write results to file
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine("Validation completed. Results written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}