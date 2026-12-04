// Load an HTML file, validate, create a summary with total errors, total warnings, and overall success, and save to overall_summary.txt.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "overall_summary.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Summarize results
            int totalErrors = 0;
            int totalWarnings = 0;

            foreach (var ruleResult in validationResult.Details)
            {
                totalErrors += ruleResult.Errors.Count;
                totalWarnings += ruleResult.Warnings.Count;
            }

            string summary = $"Success: {validationResult.Success}{Environment.NewLine}" +
                             $"Total Errors: {totalErrors}{Environment.NewLine}" +
                             $"Total Warnings: {totalWarnings}{Environment.NewLine}";

            // Save summary to file
            File.WriteAllText(outputPath, summary);

            Console.WriteLine("Validation completed. Summary saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}