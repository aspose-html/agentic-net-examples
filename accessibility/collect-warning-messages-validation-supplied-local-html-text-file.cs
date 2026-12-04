// For supplied local HTML, collect all warning messages from validation and write them to a Text file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "warnings.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file path
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create an accessibility validator using the default rule set
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator();

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect all warning messages
            List<string> warnings = new List<string>();
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (ITechniqueResult technique in ruleResult.Warnings)
                {
                    if (technique?.Error != null)
                    {
                        warnings.Add(technique.Error.ErrorMessage);
                    }
                }
            }

            // Write warnings to a text file
            File.WriteAllLines(outputPath, warnings);
            Console.WriteLine($"Collected {warnings.Count} warning(s). Written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}