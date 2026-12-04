// For supplied local HTML, run WebAccessibility validation, obtain SaveToString output, and write it to a Text file.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "validation_report.txt";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Load the HTML document from the file path
            HTMLDocument document = new HTMLDocument(sourcePath);

            // Create the accessibility validator
            AccessibilityValidator validator = new WebAccessibility().CreateValidator();

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Get the validation report as a string
            string report = validationResult.SaveToString();

            // Write the report to a text file
            File.WriteAllText(outputPath, report);

            Console.WriteLine("Accessibility validation completed. Report saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}