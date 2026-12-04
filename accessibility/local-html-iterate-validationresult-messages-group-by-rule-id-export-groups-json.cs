// For supplied local HTML, iterate over ValidationResult messages, group them by rule ID, and export the grouping to groups.json.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Initialize WebAccessibility and validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Group messages by rule code
            var groups = new Dictionary<string, List<string>>();

            if (!validationResult.Success)
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    string ruleCode = ruleResult.Rule.Code;

                    if (!groups.ContainsKey(ruleCode))
                    {
                        groups[ruleCode] = new List<string>();
                    }

                    // Errors
                    foreach (var technique in ruleResult.Errors)
                    {
                        groups[ruleCode].Add(technique.Error.ErrorMessage);
                    }

                    // Warnings
                    foreach (var technique in ruleResult.Warnings)
                    {
                        groups[ruleCode].Add(technique.Error.ErrorMessage);
                    }
                }
            }

            // Serialize groups to JSON and save
            string json = JsonSerializer.Serialize(groups, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("groups.json", json);

            Console.WriteLine("Validation grouping saved to groups.json");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}