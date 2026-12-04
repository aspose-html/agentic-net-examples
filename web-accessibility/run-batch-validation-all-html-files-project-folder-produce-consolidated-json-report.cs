// Run batch validation on all HTML files in a project folder and produce a consolidated JSON report.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "HTMLFiles";
            string outputJsonPath = "validation_report.json";

            // Ensure the input folder exists
            Directory.CreateDirectory(inputFolder);

            // Create a sample HTML file if none exist
            string[] existingFiles = Directory.GetFiles(inputFolder, "*.html");
            if (existingFiles.Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Get all HTML files in the folder
            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");

            // Initialize accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Prepare report collection
            List<Dictionary<string, object>> report = new List<Dictionary<string, object>>();

            int index = 1;
            foreach (string filePath in htmlFiles)
            {
                using (HTMLDocument document = new HTMLDocument(filePath))
                {
                    ValidationResult validationResult = validator.Validate(document);
                    string summary = validationResult.SaveToString();

                    var entry = new Dictionary<string, object>
                    {
                        { "Index", index },
                        { "File", filePath },
                        { "Success", validationResult.Success },
                        { "Summary", summary }
                    };
                    report.Add(entry);
                }
                index++;
            }

            // Serialize report to JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJsonPath, json);

            Console.WriteLine($"Validation report saved to {outputJsonPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}