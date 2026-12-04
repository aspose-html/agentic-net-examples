// Load an HTML file, validate, list each rule's code with its technique result messages, and save to full_rule_details.txt.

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Build report
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Accessibility Validation Report");
            sb.AppendLine($"Success: {validationResult.Success}");
            sb.AppendLine();

            if (!validationResult.Success)
            {
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    sb.AppendLine($"Rule Code: {ruleResult.Rule.Code}");
                    foreach (ITechniqueResult techResult in ruleResult.Errors)
                    {
                        sb.AppendLine($"  Error: {techResult.Error.ErrorMessage}");
                    }
                    foreach (ITechniqueResult techResult in ruleResult.Warnings)
                    {
                        sb.AppendLine($"  Warning: {techResult.Error.ErrorMessage}");
                    }
                    sb.AppendLine();
                }
            }

            // Save detailed report to file
            string outputPath = "full_rule_details.txt";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Validation completed. Report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}