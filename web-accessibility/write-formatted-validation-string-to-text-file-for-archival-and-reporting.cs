// Write the formatted validation string to a text file for archival and reporting.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

            // Validate the document
            Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);

            // Get formatted validation string
            string report = result.SaveToString();

            // Write the report to a text file
            string outputPath = "validation_report.txt";
            File.WriteAllText(outputPath, report);

            Console.WriteLine($"Validation report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}