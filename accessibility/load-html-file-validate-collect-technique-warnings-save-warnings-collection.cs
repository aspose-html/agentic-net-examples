// Load an HTML file, validate, collect all technique messages marked as warnings, and save them to warnings_collection.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "warnings_collection.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a WebAccessibility instance and a validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator =
                webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect warning messages
            System.Collections.Generic.List<string> warnings = new System.Collections.Generic.List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                {
                    if (technique != null && technique.Error != null)
                    {
                        warnings.Add(technique.Error.ErrorMessage);
                    }
                }
            }

            // Save warnings to a text file
            System.IO.File.WriteAllLines(outputPath, warnings);
            Console.WriteLine($"Collected {warnings.Count} warning(s) and saved to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}