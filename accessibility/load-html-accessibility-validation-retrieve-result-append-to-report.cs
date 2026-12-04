// Load an HTML file, run accessibility validation, retrieve ValidationResult string, and append it to an existing report.txt file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create WebAccessibility and validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Get validation result as string
            string resultString = validationResult.SaveToString();

            // Append result to report.txt
            string reportPath = "report.txt";
            System.IO.File.AppendAllText(reportPath, resultString + System.Environment.NewLine);

            Console.WriteLine("Accessibility validation completed. Result appended to " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}