// Verify that all code blocks are fenced with backticks and correct any that use indentation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve a principle, guideline, and criterion (example codes)
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1.1");
            Aspose.Html.Accessibility.Guideline guideline = principle?.GetGuideline("1.1.1");
            Aspose.Html.Accessibility.Criterion criterion = guideline?.GetCriterion("1.1.1.1");

            // If the criterion exists, display its details and sufficient techniques
            if (criterion != null)
            {
                Console.WriteLine("{0}:{1} - {2}", criterion.Code, criterion.Description, criterion.Level);
                foreach (Aspose.Html.Accessibility.IRule technique in criterion.SufficientTechniques)
                {
                    Console.WriteLine("{0}:{1}", technique.Code, technique.Description);
                }
            }

            // Sample HTML content to validate
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load the HTML content into a document (using two‑argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a validator with the default rule set (All)
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Process validation details
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        Console.WriteLine(techResult.Error.ErrorMessage);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}