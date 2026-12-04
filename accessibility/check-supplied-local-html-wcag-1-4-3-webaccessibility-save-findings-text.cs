// Check supplied local HTML against WCAG criterion 1.4.3 using WebAccessibility and save the findings as text.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "validation_report.txt";

            // Ensure a sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Example content.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file path
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create WebAccessibility and validator for all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Get the validation report as text
            string reportText = validationResult.SaveToString();

            // Save the report to a text file
            File.WriteAllText(outputPath, reportText);

            Console.WriteLine("Accessibility validation completed. Report saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}