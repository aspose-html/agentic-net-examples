// Select the first three IRule objects from the Rules collection, create a validator, validate the HTMLDocument, and save messages to subset.txt.

using System;
using System.IO;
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
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            // Load HTMLDocument from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Validate the document
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write messages of the first three rules to subset.txt
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter("subset.txt"))
            {
                int processed = 0;
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (processed >= 3)
                        break;

                    IRule rule = ruleResult.Rule;
                    writer.WriteLine($"Rule Code: {rule.Code}");
                    writer.WriteLine($"Rule Description: {rule.Description}");

                    if (!ruleResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            writer.WriteLine($"Error: {techResult.Error.ErrorMessage}");
                        }
                    }

                    writer.WriteLine();
                    processed++;
                }
            }

            Console.WriteLine("Validation messages saved to subset.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}