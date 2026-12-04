// For supplied local HTML, compute percentage of passed rules and write the metric to a plain text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file and output metric file paths
            string inputPath = "sample.html";
            string outputPath = "AccessibilityPassPercentage.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the file path
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Compute percentage of passed rules
            int totalRules = validationResult.Details.Count;
            int passedRules = 0;
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
            {
                if (detail.Success)
                {
                    passedRules++;
                }
            }

            double passPercentage = totalRules > 0 ? (double)passedRules / totalRules * 100.0 : 0.0;
            string report = $"Passed Rules: {passedRules}/{totalRules} ({passPercentage:F2}%)";

            // Write the metric to a plain text file
            System.IO.File.WriteAllText(outputPath, report);

            System.Console.WriteLine("Accessibility validation completed.");
            System.Console.WriteLine($"Report written to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}