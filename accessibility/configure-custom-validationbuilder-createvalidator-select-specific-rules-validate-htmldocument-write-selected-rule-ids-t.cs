// Configure a custom ValidationBuilder via CreateValidator(Action<ValidationBuilder>) to select specific rules, validate the HTMLDocument, and write selected rule IDs to custom.txt.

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
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";

            // Load HTML document from string (inline content)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a validator with custom rule selection
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
                {
                    // Select only HTML rules and include all validation levels
                    builder.UseHTML();
                    builder.AllLevels();
                });

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Write selected rule IDs (codes) to custom.txt
                string outputPath = "custom.txt";
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (RuleValidationResult detail in validationResult.Details)
                    {
                        if (detail.Rule != null)
                        {
                            writer.WriteLine(detail.Rule.Code);
                        }
                    }
                }

                Console.WriteLine("Validation completed. Rule IDs written to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}