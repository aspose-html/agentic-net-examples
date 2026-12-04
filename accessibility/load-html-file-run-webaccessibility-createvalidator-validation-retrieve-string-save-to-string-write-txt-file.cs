// Load an HTML file, run WebAccessibility.CreateValidator validation, retrieve string via SaveToString, and write it to a .txt file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string reportPath = "validation_report.txt";

            // Ensure a sample HTML file exists
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create the accessibility validator
            Aspose.Html.Accessibility.AccessibilityValidator validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Get validation report as string
            string reportContent = validationResult.SaveToString();

            // Write the report to a text file
            File.WriteAllText(reportPath, reportContent);

            Console.WriteLine("Accessibility validation completed. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}