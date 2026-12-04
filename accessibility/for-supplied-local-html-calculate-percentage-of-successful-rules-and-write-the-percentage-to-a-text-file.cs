// For supplied local HTML, calculate percentage of successful rules and write the percentage to a Text file.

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
            string inputHtmlPath = "sample.html";
            string outputTextPath = "validation_percentage.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputHtmlPath);

            // Create WebAccessibility and validator for all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Calculate success percentage
            int totalRules = 0;
            int successfulRules = 0;
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                totalRules++;
                if (ruleResult.Success)
                {
                    successfulRules++;
                }
            }

            double percentage = totalRules > 0 ? (successfulRules * 100.0) / totalRules : 0.0;
            string resultText = $"Successful Rules: {successfulRules}/{totalRules} ({percentage:F2}%)";

            // Write the percentage to a text file
            File.WriteAllText(outputTextPath, resultText);

            // Optionally, display the result
            Console.WriteLine(resultText);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}