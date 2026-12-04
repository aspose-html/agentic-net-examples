// Fail a CI build when ValidationResult contains any error‑level findings to enforce accessibility standards.

using System;

namespace AccessibilityCheckExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Sample HTML content; replace with actual content as needed.
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Header</h1></body></html>";
                // Load HTML from string using a dummy base URI.
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
                {
                    // Create accessibility validator with all rules.
                    Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                    // Perform validation.
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    if (!validationResult.Success)
                    {
                        bool hasError = false;

                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                                {
                                    // Print each error message.
                                    System.Console.WriteLine(techResult.Error.ErrorMessage);
                                    hasError = true;
                                }
                            }
                        }

                        // Fail the build if any error‑level findings were detected.
                        if (hasError)
                        {
                            Environment.Exit(1);
                        }
                        else
                        {
                            System.Console.WriteLine("Validation completed with warnings only.");
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("Accessibility validation passed with no errors.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Console.Error.WriteLine($"Unexpected error: {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}