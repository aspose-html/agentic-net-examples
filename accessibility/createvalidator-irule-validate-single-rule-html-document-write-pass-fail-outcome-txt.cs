// Use CreateValidator(IRule) to validate a single rule against the HTMLDocument, and write the pass/fail outcome to outcome.txt.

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

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve a single rule (example: rule code "1.1.1")
            Aspose.Html.Accessibility.IRule rule = webAccessibility.Rules.GetRules(new string[] { "1.1.1" })[0];

            // Create validator for the specific rule
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(rule);

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Determine pass/fail outcome
            string outcome = validationResult.Success ? "Pass" : "Fail";

            // Write outcome to file
            File.WriteAllText("outcome.txt", outcome);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}