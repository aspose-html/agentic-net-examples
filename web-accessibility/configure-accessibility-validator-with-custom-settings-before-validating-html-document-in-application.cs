// Configure an AccessibilityValidator with custom settings before validating an HTML document in the application.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve a principle and a guideline (using sample codes)
            var principle = webAccessibility.Rules.GetPrinciple("WCAG2.0");
            var guideline = principle.GetGuideline("2.0.1");

            // Configure custom validation settings
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder = builder.UseHTML().AllLevels();

            // Create the validator with the custom settings
            var validator = webAccessibility.CreateValidator(guideline, builder);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Output results
            if (validationResult.Success)
            {
                System.Console.WriteLine("Accessibility validation succeeded.");
            }
            else
            {
                System.Console.WriteLine("Accessibility validation failed.");
                foreach (var ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (var techniqueResult in ruleResult.Errors)
                        {
                            System.Console.WriteLine(techniqueResult.Error.ErrorMessage);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}