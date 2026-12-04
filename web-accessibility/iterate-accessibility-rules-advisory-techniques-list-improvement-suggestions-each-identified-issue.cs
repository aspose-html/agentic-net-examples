// Iterate AccessibilityRules.AdvisoryTechniques to list improvement suggestions for each identified issue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an accessibility issue (image without alt attribute)
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src='image.png'></body></html>";

            // Initialize WebAccessibility and create a validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML content (use two‑argument constructor to avoid file‑not‑found errors)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                if (!validationResult.Success)
                {
                    // Iterate over rule results
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            // Iterate over technique errors for the rule
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                            {
                                // If the error target is an HTML element, retrieve its tag name
                                if (techniqueResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techniqueResult.Error.Target.Item;
                                    string tagName = element.TagName;
                                    Console.WriteLine($"Tag: {tagName}, Suggestion: {techniqueResult.Error.ErrorMessage}");
                                }
                                else
                                {
                                    Console.WriteLine($"Suggestion: {techniqueResult.Error.ErrorMessage}");
                                }
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("No accessibility issues detected.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}