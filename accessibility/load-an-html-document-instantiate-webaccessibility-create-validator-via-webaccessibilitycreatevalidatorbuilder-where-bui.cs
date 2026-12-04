// Load an HTML document, instantiate WebAccessibility, create validator via WebAccessibility.CreateValidator(builder) where builder uses UseHTML, validate, and write report to builder_html_report.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
            // Load HTML document from string (using a dummy base URI)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Initialize WebAccessibility
            WebAccessibility webAccessibility = new WebAccessibility();

            // Create validator with a builder that uses HTML validation and all levels
            var validator = webAccessibility.CreateValidator(builder => builder.UseHTML().AllLevels());

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Get report as string
            string report = validationResult.SaveToString();

            // Write report to file
            string reportPath = "builder_html_report.txt";
            File.WriteAllText(reportPath, report);

            Console.WriteLine("Accessibility validation completed. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}