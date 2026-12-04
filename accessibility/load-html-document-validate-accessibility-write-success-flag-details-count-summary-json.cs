// Load an HTML document, validate accessibility, and write Success flag and Details count summary to a JSON file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create WebAccessibility and validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Prepare JSON result
            var resultObject = new
            {
                Success = validationResult.Success,
                DetailsCount = validationResult.Details.Count
            };
            string json = System.Text.Json.JsonSerializer.Serialize(resultObject);

            // Write JSON to file
            string outputPath = "validation_result.json";
            System.IO.File.WriteAllText(outputPath, json);

            System.Console.WriteLine("Validation completed. Result saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}