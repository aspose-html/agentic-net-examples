// Load a local HTML file, instantiate WebAccessibility, obtain validator, validate document, save full results as JSON.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "validation_result.json";

            // Ensure a minimal HTML file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document from the file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create a WebAccessibility instance and obtain a validator
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

                // Validate the document
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Get the full validation result as a string (treated as JSON)
                string jsonResult = validationResult.SaveToString();

                // Save the result to a JSON file
                File.WriteAllText(outputPath, jsonResult);
            }

            Console.WriteLine("Accessibility validation completed. Results saved to: " + Path.GetFullPath("validation_result.json"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}