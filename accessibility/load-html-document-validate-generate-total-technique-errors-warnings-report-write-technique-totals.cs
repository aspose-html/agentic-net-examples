// Load an HTML document, validate, generate a report of total technique errors and total technique warnings, and write to technique_totals.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Count technique errors and warnings
            int totalErrors = 0;
            int totalWarnings = 0;
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                totalErrors += ruleResult.Errors.Count;
                totalWarnings += ruleResult.Warnings.Count;
            }

            // Write totals to report file
            string reportPath = "technique_totals.txt";
            string reportContent = $"Total Technique Errors: {totalErrors}{Environment.NewLine}Total Technique Warnings: {totalWarnings}";
            File.WriteAllText(reportPath, reportContent);

            Console.WriteLine("Validation completed. Report written to " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}