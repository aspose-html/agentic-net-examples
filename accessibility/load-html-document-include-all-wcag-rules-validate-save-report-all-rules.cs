// Load an HTML document, apply ValidationBuilder.All to include every WCAG rule, validate, and save the report to all_rules.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create WebAccessibility instance
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Create validator with all WCAG rules
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Save validation report to file
            using (var writer = new StreamWriter("all_rules.txt"))
            {
                validationResult.SaveTo(writer);
            }

            Console.WriteLine("Validation completed. Report saved to all_rules.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}