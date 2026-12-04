// Load an HTML file from a local path into the validator for WCAG analysis.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define the path to the HTML file
            string htmlPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlPath, sampleContent);
            }

            // Initialize WebAccessibility and create a validator for all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the local file path
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Perform WCAG validation
            var validationResult = validator.Validate(document);

            // Process validation results
            if (!validationResult.Success)
            {
                foreach (var detail in validationResult.Details)
                {
                    Console.WriteLine($"Rule: {detail.Rule.Code} - {detail.Rule.Description} - Success: {detail.Success}");
                    foreach (var technique in detail.Errors)
                    {
                        Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Validation succeeded with no issues.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}