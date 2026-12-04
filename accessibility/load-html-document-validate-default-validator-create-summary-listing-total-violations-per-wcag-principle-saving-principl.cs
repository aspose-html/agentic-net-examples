// Load an HTMLDocument, validate with the default validator, then create a summary listing total violations per WCAG principle, saving to principleSummary.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1><img src='image.png' alt=''></body></html>";
            // Load HTMLDocument from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create WebAccessibility and validator with default (all) rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Summarize violations per WCAG principle (using the first segment of rule code as principle identifier)
            var principleSummary = new Dictionary<string, int>();
            if (!validationResult.Success)
            {
                foreach (RuleValidationResult detail in validationResult.Details)
                {
                    if (!detail.Success)
                    {
                        string ruleCode = detail.Rule.Code; // e.g., "1.1.1"
                        string principleKey = ruleCode.Split('.')[0]; // "1"
                        if (!principleSummary.ContainsKey(principleKey))
                        {
                            principleSummary[principleKey] = 0;
                        }
                        principleSummary[principleKey]++;
                    }
                }
            }

            // Write summary to file
            string outputPath = "principleSummary.txt";
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var kvp in principleSummary)
                {
                    writer.WriteLine($"Principle {kvp.Key}: {kvp.Value} violation(s)");
                }
            }

            Console.WriteLine("Validation summary saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}