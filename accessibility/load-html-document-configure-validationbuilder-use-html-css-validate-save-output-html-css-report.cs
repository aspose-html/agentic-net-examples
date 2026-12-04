// Load an HTML document, configure ValidationBuilder to use HTML and CSS technologies, validate, and save output to html_css_report.txt.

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
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure validator for HTML and CSS technologies
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseHTML();
                builder.UseCSS();
                builder.AllLevels();
            });

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save validation report
            string reportPath = "html_css_report.txt";
            string reportContent = validationResult.SaveToString();
            File.WriteAllText(reportPath, reportContent);

            // Optional: output result to console
            Console.WriteLine("Validation completed. Success: " + validationResult.Success);
            Console.WriteLine("Report saved to: " + Path.GetFullPath(reportPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}