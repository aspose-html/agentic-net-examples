// For supplied local HTML, after validation, retrieve ValidationResult.Success and write the boolean flag to a text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file if it does not exist
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>"
                );
            }

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
            bool success = validationResult.Success;

            // Write the boolean result to a text file
            string outputPath = "validation_result.txt";
            System.IO.File.WriteAllText(outputPath, success.ToString());

            System.Console.WriteLine($"Validation success: {success}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}