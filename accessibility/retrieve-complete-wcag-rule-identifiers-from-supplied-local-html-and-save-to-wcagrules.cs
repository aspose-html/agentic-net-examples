// For supplied local HTML, retrieve the complete set of WCAG rules via WebAccessibility.Rules, and save their identifiers to wcagRules.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file if it does not exist
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create WebAccessibility and validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation (optional, ensures rules are initialized)
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Retrieve all WCAG rule identifiers via WebAccessibility.Rules
            HashSet<string> ruleIds = new HashSet<string>();
            foreach (var principle in webAccessibility.Rules.GetPrinciples())
            {
                // Assuming Principle has a collection of Guidelines
                var guidelinesProp = principle.GetType().GetProperty("Guidelines");
                if (guidelinesProp == null) continue;
                var guidelines = guidelinesProp.GetValue(principle) as System.Collections.IEnumerable;
                if (guidelines == null) continue;

                foreach (var guideline in guidelines)
                {
                    // Assuming Guideline has a collection of Criteria
                    var criteriaProp = guideline.GetType().GetProperty("Criteria");
                    if (criteriaProp == null) continue;
                    var criteria = criteriaProp.GetValue(guideline) as System.Collections.IEnumerable;
                    if (criteria == null) continue;

                    foreach (var criterion in criteria)
                    {
                        // Assuming Criterion has a collection of Rules
                        var rulesProp = criterion.GetType().GetProperty("Rules");
                        if (rulesProp == null) continue;
                        var rules = rulesProp.GetValue(criterion) as System.Collections.IEnumerable;
                        if (rules == null) continue;

                        foreach (var rule in rules)
                        {
                            // Assuming Rule has a Code property
                            var codeProp = rule.GetType().GetProperty("Code");
                            if (codeProp == null) continue;
                            var code = codeProp.GetValue(rule) as string;
                            if (!string.IsNullOrEmpty(code))
                            {
                                ruleIds.Add(code);
                            }
                        }
                    }
                }
            }

            // Save identifiers to wcagRules.txt
            string outputPath = "wcagRules.txt";
            File.WriteAllLines(outputPath, ruleIds);
            Console.WriteLine($"Saved {ruleIds.Count} WCAG rule identifiers to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}