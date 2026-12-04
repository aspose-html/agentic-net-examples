// Load an HTML document, run validation, get ValidationResult string, prepend a header, and save to a report.txt file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlFilePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
            File.WriteAllText(htmlFilePath, htmlContent);

            // Load HTML document
            using (HTMLDocument document = new HTMLDocument(htmlFilePath))
            {
                // Create validator and run validation
                AccessibilityValidator validator = new WebAccessibility().CreateValidator();
                ValidationResult validationResult = validator.Validate(document);

                // Get validation result as string
                string resultString = validationResult.SaveToString();

                // Prepare report content with header
                string reportContent = "Accessibility Validation Report\r\n" + resultString;

                // Save report to file
                string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "report.txt");
                File.WriteAllText(reportPath, reportContent);

                Console.WriteLine("Validation report saved to: " + reportPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}