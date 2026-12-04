// For supplied local HTML, generate summary of all criteria for guideline "1.2" and save to SummaryGuideline1_2.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility objects
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.2");
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Build summary of all criteria (rules) for the guideline
            StringBuilder summaryBuilder = new StringBuilder();
            summaryBuilder.AppendLine("Summary of criteria for guideline 1.2:");
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                string line = $"{ruleResult.Rule.Code}: {ruleResult.Rule.Description} - Success: {ruleResult.Success}";
                summaryBuilder.AppendLine(line);
            }

            // Save summary to file
            string outputPath = "SummaryGuideline1_2.txt";
            File.WriteAllText(outputPath, summaryBuilder.ToString());

            Console.WriteLine($"Summary saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}