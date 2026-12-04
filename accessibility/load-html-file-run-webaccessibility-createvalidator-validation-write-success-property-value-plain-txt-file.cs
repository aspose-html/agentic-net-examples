// Load an HTML file, run WebAccessibility.CreateValidator validation, and write Success property value to a plain .txt file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "validation_success.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create a WebAccessibility instance and a validator
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Write the Success property value to a text file
                File.WriteAllText(outputPath, validationResult.Success.ToString());

                // Optionally, output to console
                Console.WriteLine("Validation success: " + validationResult.Success);
                Console.WriteLine("Result written to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}