// For supplied local HTML, after validation with rule validator, call ValidationResult.SaveToString and store to ReportRulesString.txt.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string reportPath = "ReportRulesString.txt";

            // Ensure the sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Get the validation report as a string
            string reportContent = validationResult.SaveToString();

            // Save the report to a text file
            File.WriteAllText(reportPath, reportContent);

            Console.WriteLine("Validation completed successfully. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}