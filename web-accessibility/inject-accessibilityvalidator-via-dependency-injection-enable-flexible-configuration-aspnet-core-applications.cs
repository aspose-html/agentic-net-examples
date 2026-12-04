// Inject AccessibilityValidator via dependency injection to enable flexible configuration in ASP.NET Core applications.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

namespace AccessibilityDemo
{
    // Simple service that receives an AccessibilityValidator via constructor injection
    public class AccessibilityService
    {
        private readonly AccessibilityValidator _validator;

        public AccessibilityService(AccessibilityValidator validator)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public void ValidateDocument(HTMLDocument document)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));

            ValidationResult validationResult = _validator.Validate(document);

            if (validationResult.Success)
            {
                Console.WriteLine("Document passed accessibility validation.");
            }
            else
            {
                Console.WriteLine("Document failed accessibility validation. Errors:");
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (ITechniqueResult techResult in ruleResult.Errors)
                        {
                            Console.WriteLine($"- {techResult.Error.ErrorMessage}");
                        }
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML content
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";

                // Load HTML document from inline content
                HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

                // Create WebAccessibility and validator (injectable)
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Use the service with injected validator
                AccessibilityService service = new AccessibilityService(validator);
                service.ValidateDocument(document);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}