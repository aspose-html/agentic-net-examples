// Load an HTML file, validate, compute the percentage of technique errors relative to total technique results, and save to error_percentage.txt.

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
            string outputPath = "error_percentage.txt";

            // Ensure the sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Compute technique error percentage
            int totalTechniques = 0;
            int errorTechniques = 0;

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (ruleResult.Results != null)
                    totalTechniques += ruleResult.Results.Count;
                if (ruleResult.Errors != null)
                    errorTechniques += ruleResult.Errors.Count;
            }

            double percentage = 0;
            if (totalTechniques > 0)
                percentage = (double)errorTechniques / totalTechniques * 100.0;

            // Save the result to a text file
            string resultText = $"Technique error percentage: {percentage:F2}%";
            File.WriteAllText(outputPath, resultText);

            System.Console.WriteLine("Validation completed. Result saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}