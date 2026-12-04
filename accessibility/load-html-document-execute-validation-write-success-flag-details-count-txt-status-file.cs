// Load an HTML document, execute validation, and write Success flag and Details count to a .txt status file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare status output
            string statusPath = "validation_status.txt";
            string statusContent = $"Success: {validationResult.Success}{Environment.NewLine}Details count: {validationResult.Details.Count}";

            // Write status to file
            File.WriteAllText(statusPath, statusContent);

            Console.WriteLine($"Validation completed. Status written to '{statusPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}