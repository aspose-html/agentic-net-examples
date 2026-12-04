// Load an HTML file, validate, iterate RuleValidationResult collection, count rules with Success true, and write count to passed_rule_count.txt.

using System;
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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "passed_rule_count.txt";

            // Ensure the sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Count passed rules
            int passedCount = 0;
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                if (ruleResult.Success)
                {
                    passedCount++;
                }
            }

            // Write the count to a file
            File.WriteAllText(outputPath, passedCount.ToString());

            // Optional: indicate success
            Console.WriteLine("Validation completed. Passed rules count: " + passedCount);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}