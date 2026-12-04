// Load an HTML document, validate, count rules with only warnings and no errors, and save to warnings_only_count.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var validationResult = validator.Validate(document);

            // Count rules that have only warnings (no errors)
            int warningsOnlyCount = 0;
            foreach (var ruleResult in validationResult.Details)
            {
                var errors = ruleResult.Errors;
                var warnings = ruleResult.Warnings;
                if ((errors == null || errors.Count == 0) && warnings != null && warnings.Count > 0)
                {
                    warningsOnlyCount++;
                }
            }

            // Save the count to a text file
            string outputPath = "warnings_only_count.txt";
            System.IO.File.WriteAllText(outputPath, warningsOnlyCount.ToString());
            System.Console.WriteLine($"Warnings‑only rule count saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}