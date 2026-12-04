// For supplied local HTML, after validation, retrieve ValidationResult.Success and write the boolean flag to a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);
            bool success = validationResult.Success;

            // Write result to JSON file
            var json = System.Text.Json.JsonSerializer.Serialize(new { Success = success });
            File.WriteAllText("validationResult.json", json);

            Console.WriteLine($"Validation success: {success}");
            Console.WriteLine("Result written to validationResult.json");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}