// Load an HTML file, validate, create a CSV with Rule.Code, Success, and technique result count, and save to rule_summary.csv.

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
            string outputCsvPath = "rule_summary.csv";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create accessibility validator with all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Write CSV header
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                writer.WriteLine("Rule.Code,Success,TechniqueResultCount");

                // Iterate over each rule validation result
                IList<RuleValidationResult> details = validationResult.Details;
                foreach (RuleValidationResult ruleResult in details)
                {
                    string ruleCode = ruleResult.Rule.Code;
                    bool success = ruleResult.Success;

                    int techniqueCount = 0;
                    if (ruleResult.Errors != null)
                        techniqueCount += ruleResult.Errors.Count;
                    if (ruleResult.Warnings != null)
                        techniqueCount += ruleResult.Warnings.Count;

                    writer.WriteLine($"{ruleCode},{success},{techniqueCount}");
                }
            }

            Console.WriteLine($"Validation summary saved to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}