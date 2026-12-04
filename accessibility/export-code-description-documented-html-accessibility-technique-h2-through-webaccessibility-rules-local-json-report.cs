// Export Code and Description for documented HTML accessibility technique H2 through WebAccessibility.Rules to a local JSON report.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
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
            const string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Header</h1></body></html>";
            // Load HTML document from inline content
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create WebAccessibility and validator
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);
                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Retrieve the technique with code "H2"
                var rule = webAccessibility.Rules.GetRules(new string[] { "H2" }).FirstOrDefault();
                if (rule == null)
                {
                    Console.WriteLine("Technique H2 not found in the accessibility rules.");
                    return;
                }

                // Prepare data for JSON report
                var techniqueInfo = new List<TechniqueInfo>
                {
                    new TechniqueInfo
                    {
                        Code = rule.Code,
                        Description = rule.Description
                    }
                };

                // Serialize to JSON
                string json = JsonSerializer.Serialize(techniqueInfo, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON report to file
                const string outputPath = "technique_H2.json";
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Technique H2 information exported to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private class TechniqueInfo
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }
}