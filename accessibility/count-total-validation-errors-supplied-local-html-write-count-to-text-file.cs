// For supplied local HTML, count total validation errors and write the count to a Text file.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file and output text file paths
            string inputHtmlPath = "sample.html";
            string outputTextPath = "errorCount.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document from the file path
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Create the accessibility validator with all validation rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Count total validation errors
            int totalErrors = 0;
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                totalErrors += ruleResult.Errors.Count;
            }

            // Write the error count to the output text file
            File.WriteAllText(outputTextPath, totalErrors.ToString());

            Console.WriteLine($"Validation completed. Total errors: {totalErrors}");
            Console.WriteLine($"Error count written to: {outputTextPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}