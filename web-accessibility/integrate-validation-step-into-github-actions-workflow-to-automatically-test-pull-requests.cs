// Integrate the validation step into a GitHub Actions workflow to automatically test pull requests.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input HTML file (created if missing)
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, world!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            Console.WriteLine($"Validation Success: {validationResult.Success}");

            if (!validationResult.Success)
            {
                foreach (var detail in validationResult.Details)
                {
                    Console.WriteLine($"Rule Code: {detail.Rule.Code}");
                    Console.WriteLine($"Description: {detail.Rule.Description}");
                    Console.WriteLine($"Rule Passed: {detail.Success}");

                    // Output any errors for the rule
                    foreach (var technique in detail.Errors)
                    {
                        Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }

                    Console.WriteLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}