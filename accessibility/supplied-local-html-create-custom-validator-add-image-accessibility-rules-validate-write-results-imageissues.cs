// For supplied local HTML, create a custom validator using Action<ValidationBuilder> that adds only rules related to image accessibility, validate, and write results to imageIssues.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src=\"image.png\"></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Get the guideline for non‑text content (image accessibility)
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("Perceivable");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.1.1");

            // Create a validator that includes only this guideline
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write image‑related accessibility issues to a text file
            string outputPath = "imageIssues.txt";
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (!validationResult.Success)
                {
                    foreach (RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (ITechniqueResult techResult in ruleResult.Errors)
                            {
                                if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                    if (string.Equals(element.TagName, "IMG", StringComparison.OrdinalIgnoreCase))
                                    {
                                        writer.WriteLine($"Element: <{element.TagName}> - Issue: {techResult.Error.ErrorMessage}");
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    writer.WriteLine("No accessibility issues found.");
                }
            }

            Console.WriteLine($"Validation completed. Image issues written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}