// Load an HTML file, set ValidationBuilder to use only CSS technology, validate, and save the results to css_report.txt.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><style>body { color: red; }</style></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a validator that checks only CSS technology
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseCSS();
                builder.AllLevels();
            });

            // Perform validation
            ValidationResult result = validator.Validate(document);

            // Save the validation report to a text file
            string report = result.SaveToString();
            File.WriteAllText("css_report.txt", report);

            Console.WriteLine("Validation completed. Report saved to css_report.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}