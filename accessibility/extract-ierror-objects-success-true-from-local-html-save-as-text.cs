// For supplied local HTML, extract IError objects where Success is true and save them as Text.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output text file paths
            string sourcePath = "sample.html";
            string outputPath = "errors.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect error messages where Success is true
            List<string> errorMessages = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                {
                    Aspose.Html.Accessibility.IError error = techniqueResult.Error;
                    if (error != null && error.Success)
                    {
                        errorMessages.Add(error.ErrorMessage);
                    }
                }
            }

            // Save the collected error messages to a text file
            File.WriteAllLines(outputPath, errorMessages);

            Console.WriteLine($"Accessibility validation completed. {errorMessages.Count} successful errors saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}