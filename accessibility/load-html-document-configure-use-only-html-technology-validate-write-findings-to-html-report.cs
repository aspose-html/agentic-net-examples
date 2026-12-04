// Load an HTML document, configure ValidationBuilder to use only HTML technology, validate, and write the findings to html_report.txt.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a validator that uses only HTML technology and all validation levels
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(builder => builder.UseHTML().AllLevels());

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Get the validation report as a string
            string report = validationResult.SaveToString();

            // Write the report to a file
            string outputPath = "html_report.txt";
            System.IO.File.WriteAllText(outputPath, report);

            Console.WriteLine("Validation completed. Report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}