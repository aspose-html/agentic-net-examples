// Log all validation messages to a file for further analysis and troubleshooting by developers.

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
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            // Log file path
            string logPath = "validation_log.txt";

            // Create accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator();

            // Load HTML document from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Build log content
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Accessibility Validation Report");
            sb.AppendLine("Overall Success: " + validationResult.Success);
            sb.AppendLine();

            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                sb.AppendLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description} - Success: {ruleResult.Success}");
                foreach (ITechniqueResult technique in ruleResult.Errors)
                {
                    sb.AppendLine($"  Error: {technique.Error.ErrorMessage}");
                }
                foreach (ITechniqueResult technique in ruleResult.Warnings)
                {
                    sb.AppendLine($"  Warning: {technique.Error.ErrorMessage}");
                }
                sb.AppendLine();
            }

            // Write log to file
            File.WriteAllText(logPath, sb.ToString());

            System.Console.WriteLine("Validation completed. Log saved to: " + Path.GetFullPath(logPath));
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}