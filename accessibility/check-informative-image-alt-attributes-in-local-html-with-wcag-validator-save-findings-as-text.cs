// Check informative-image alt attributes in supplied local HTML with the documented WCAG validator and save the findings as text.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file (if it does not exist)
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"">
    <img src=""image2.png"" alt=""Descriptive text"">
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the WCAG validator (using the preset that includes all rules)
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save the full validation report to a text file
            string reportPath = "validation_report.txt";
            string reportContent = validationResult.SaveToString();
            File.WriteAllText(reportPath, reportContent);

            // Additionally, write each error message to the same file for clarity
            using (StreamWriter writer = new StreamWriter(reportPath, true))
            {
                writer.WriteLine();
                writer.WriteLine("Detailed Errors:");
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                    {
                        if (technique.Error != null && !string.IsNullOrEmpty(technique.Error.ErrorMessage))
                        {
                            writer.WriteLine($"Rule: {ruleResult.Rule.Code} - {technique.Error.ErrorMessage}");
                        }
                    }
                }
            }

            Console.WriteLine($"Validation completed. Report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}