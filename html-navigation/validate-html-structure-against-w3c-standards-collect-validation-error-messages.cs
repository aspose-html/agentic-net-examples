// Validate the HTML structure against W3C standards and collect validation error messages.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content to validate
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Sample</p></body></html>";

            // Create a WebAccessibility instance and a validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load HTML from string (use two‑argument constructor to avoid file‑not‑found errors)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                if (!validationResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            // Print rule information
                            System.Console.WriteLine(ruleResult.Rule.Code + ": " + ruleResult.Rule.Description);

                            // Iterate over technique errors
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                            {
                                Aspose.Html.Accessibility.IError error = techResult.Error;
                                System.Console.WriteLine(error.ErrorMessage);

                                // If the error targets an HTML element, print its outer HTML
                                if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                    System.Console.WriteLine(element.OuterHTML);
                                }
                            }
                        }
                    }
                }
                else
                {
                    System.Console.WriteLine("HTML validation succeeded with no errors.");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}