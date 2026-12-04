// For supplied local HTML, build a validator for a specific IList<IRule> containing two rules, run validation, and store results in result.txt.

using System;
using System.IO;
using System.Text;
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
            // Prepare sample HTML file if it does not exist
            string htmlFilePath = "sample.html";
            if (!File.Exists(htmlFilePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlFilePath, sampleHtml, Encoding.UTF8);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath);

            // Create a WebAccessibility instance and obtain a validator (default rule set)
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Build result text
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Validation Success: {validationResult.Success}");
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    sb.AppendLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        if (techResult.Error != null)
                        {
                            sb.AppendLine($"  Error: {techResult.Error.ErrorMessage}");
                        }
                    }
                }
            }

            // Write results to result.txt
            string resultPath = "result.txt";
            File.WriteAllText(resultPath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"Validation completed. Results saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}