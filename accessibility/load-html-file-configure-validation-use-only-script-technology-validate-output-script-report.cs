// Load an HTML file, configure ValidationBuilder to use only Script technology, validate, and output the report to script_report.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string reportPath = "script_report.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><script>console.log('test');</script></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure accessibility validator to use only Script technology
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseScript();
                builder.AllLevels();
            });

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save the validation report to a text file
            string reportContent = validationResult.SaveToString();
            System.IO.File.WriteAllText(reportPath, reportContent);

            // Optionally, output result summary to console
            Console.WriteLine("Validation completed. Success: " + validationResult.Success);
            Console.WriteLine("Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}