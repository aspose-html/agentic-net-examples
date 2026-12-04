// Configure the validator to treat caption missing warnings as errors by adjusting severity settings.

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
            // Sample HTML with a table missing a caption (should generate a warning)
            string htmlContent = "<html><body><table><tr><td>Data</td></tr></table></body></html>";
            string baseUri = "about:blank";

            // Load the HTML content into a document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create a WebAccessibility instance and a validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Process validation results
            if (validationResult.Success)
            {
                Console.WriteLine("Validation succeeded with no errors or warnings.");
            }
            else
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    // Treat caption missing warnings as errors
                    bool isCaptionRule = ruleResult.Rule != null && ruleResult.Rule.Code != null && ruleResult.Rule.Code.IndexOf("Caption", StringComparison.OrdinalIgnoreCase) >= 0;

                    // Report errors
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        Console.WriteLine($"Error: {techResult.Error.ErrorMessage}");
                    }

                    // Report warnings (or treat as errors for caption rule)
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Warnings)
                    {
                        if (isCaptionRule)
                        {
                            Console.WriteLine($"Error (treated from warning): {techResult.Error.ErrorMessage}");
                        }
                        else
                        {
                            Console.WriteLine($"Warning: {techResult.Error.ErrorMessage}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An exception occurred: {ex.Message}");
        }
    }
}