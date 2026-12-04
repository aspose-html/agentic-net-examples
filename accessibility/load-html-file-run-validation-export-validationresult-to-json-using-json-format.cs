// Load an HTML file, run validation, and export ValidationResult to a .json file using SaveTo with JSON format.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Accessibility.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "validation_result.json";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Create the accessibility validator (default rule set)
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator();

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Save validation result as JSON
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    validationResult.SaveTo(writer, ValidationResultSaveFormat.JSON);
                }

                Console.WriteLine("Accessibility validation completed. Result saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}