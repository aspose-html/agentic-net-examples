// Load an HTML document, validate, extract technique result messages marked as warnings, group them by rule code, and save to warnings_by_rule.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            var warningsByRule = new Dictionary<string, List<string>>();

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                string ruleCode = ruleResult.Rule.Code;
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                {
                    string message = technique.Error.ErrorMessage;
                    if (!warningsByRule.ContainsKey(ruleCode))
                    {
                        warningsByRule[ruleCode] = new List<string>();
                    }
                    warningsByRule[ruleCode].Add(message);
                }
            }

            using (var writer = new StreamWriter("warnings_by_rule.txt"))
            {
                foreach (var kvp in warningsByRule)
                {
                    writer.WriteLine($"Rule: {kvp.Key}");
                    foreach (var msg in kvp.Value)
                    {
                        writer.WriteLine($"  Warning: {msg}");
                    }
                    writer.WriteLine();
                }
            }

            Console.WriteLine("Warnings saved to warnings_by_rule.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}