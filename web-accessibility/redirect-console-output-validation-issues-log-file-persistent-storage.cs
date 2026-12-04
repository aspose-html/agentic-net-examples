// Redirect console output of validation issues to a log file for persistent storage.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";

            // Create HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare log file
            string logPath = "validation_log.txt";
            using (StreamWriter logWriter = new StreamWriter(logPath, false))
            {
                logWriter.AutoFlush = true;
                // Redirect console output to the log file
                Console.SetOut(logWriter);

                Console.WriteLine("Validation Success: " + validationResult.Success);
                Console.WriteLine("=== Validation Details ===");

                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    Console.WriteLine($"Rule Code: {ruleResult.Rule.Code}");
                    Console.WriteLine($"Rule Description: {ruleResult.Rule.Description}");

                    foreach (Aspose.Html.Accessibility.ITechniqueResult errorResult in ruleResult.Errors)
                    {
                        Console.WriteLine($"  Error: {errorResult.Error.ErrorMessage}");
                    }

                    foreach (Aspose.Html.Accessibility.ITechniqueResult warningResult in ruleResult.Warnings)
                    {
                        Console.WriteLine($"  Warning: {warningResult.Error.ErrorMessage}");
                    }
                }
            }

            // Optionally inform the user where the log was saved
            Console.Error.WriteLine($"Validation log written to: {Path.GetFullPath(logPath)}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred: " + ex.Message);
        }
    }
}