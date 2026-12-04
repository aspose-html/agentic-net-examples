// Load an HTML file, validate, list rule codes that have both errors and warnings, and save to mixed_issues.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect rule codes that have both errors and warnings
            var mixedRuleCodes = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (ruleResult.Errors != null && ruleResult.Warnings != null &&
                    ruleResult.Errors.Count > 0 && ruleResult.Warnings.Count > 0)
                {
                    mixedRuleCodes.Add(ruleResult.Rule.Code);
                }
            }

            // Save the collected rule codes to a text file
            string outputPath = "mixed_issues.txt";
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (string code in mixedRuleCodes)
                {
                    writer.WriteLine(code);
                }
            }

            Console.WriteLine($"Validation completed. Mixed issue rule codes saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}