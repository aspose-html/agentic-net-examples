// Load an HTML file, configure ValidationBuilder to use HTML and Script technologies, validate, and write report to html_script_report.txt.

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
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><script>console.log('test');</script></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure accessibility validator to use HTML and Script technologies
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseHTML();
                builder.UseScript();
                builder.AllLevels();
            });

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Write validation report to file
            string reportPath = Path.Combine(Path.GetTempPath(), "html_script_report.txt");
            File.WriteAllText(reportPath, validationResult.SaveToString());

            Console.WriteLine("Validation completed. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}