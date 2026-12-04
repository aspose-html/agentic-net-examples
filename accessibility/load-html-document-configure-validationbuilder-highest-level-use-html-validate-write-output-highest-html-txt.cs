// Load an HTML document, configure ValidationBuilder.UseHighestLevel and UseHTML, validate, and write output to highest_html.txt.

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
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create WebAccessibility instance
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

                // Configure validator with UseHTML and UseHighestLevel
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
                {
                    builder.UseHTML();
                    builder.UseHighestLevel();
                });

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Write validation report to file
                using (StreamWriter writer = new StreamWriter("highest_html.txt"))
                {
                    validationResult.SaveTo(writer);
                }

                // Optional: output success status to console
                Console.WriteLine("Validation completed. Success: " + validationResult.Success);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}