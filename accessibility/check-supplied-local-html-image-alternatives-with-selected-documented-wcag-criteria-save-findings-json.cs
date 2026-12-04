// Check supplied local HTML for image alternatives with the documented selected WCAG criteria and save the findings as JSON.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "report.json";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                    "<img src='image.png' alt=''>" +
                    "</body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create an accessibility validator with all rules
            var validator = new Aspose.Html.Accessibility.WebAccessibility()
                .CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect issues for the WCAG rule 1.1.1 (Non‑text Content)
            var issues = new List<object>();
            foreach (var ruleResult in validationResult.Details)
            {
                if (ruleResult.Rule.Code == "1.1.1")
                {
                    foreach (var technique in ruleResult.Errors)
                    {
                        var error = technique.Error;
                        issues.Add(new
                        {
                            Message = error.ErrorMessage,
                            Target = error.Target
                        });
                    }
                }
            }

            // Serialize findings to JSON
            string json = JsonSerializer.Serialize(issues, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            // Save JSON report
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}