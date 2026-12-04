// Load an HTML file, validate, extract each RuleValidationResult.Results technique messages, and save them to technique_messages.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>");
            }

            // Initialize accessibility validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect technique messages
            var messages = new List<string>();

            foreach (var ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    // Errors
                    foreach (var techResult in ruleResult.Errors)
                    {
                        if (techResult.Error != null && !string.IsNullOrEmpty(techResult.Error.ErrorMessage))
                        {
                            messages.Add(techResult.Error.ErrorMessage);
                        }
                    }

                    // Warnings
                    foreach (var techResult in ruleResult.Warnings)
                    {
                        if (techResult.Error != null && !string.IsNullOrEmpty(techResult.Error.ErrorMessage))
                        {
                            messages.Add(techResult.Error.ErrorMessage);
                        }
                    }

                    // Results (additional technique messages)
                    foreach (var techResult in ruleResult.Results)
                    {
                        if (techResult.Error != null && !string.IsNullOrEmpty(techResult.Error.ErrorMessage))
                        {
                            messages.Add(techResult.Error.ErrorMessage);
                        }
                    }
                }
            }

            // Save messages to a text file
            string outputPath = "technique_messages.txt";
            File.WriteAllLines(outputPath, messages);
            Console.WriteLine($"Technique messages saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}