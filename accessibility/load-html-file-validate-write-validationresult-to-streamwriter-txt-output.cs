// Load an HTML file, validate it, and write ValidationResult to a StreamWriter, producing a .txt file.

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
            string htmlPath = "sample.html";
            string resultPath = "validation_result.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(htmlPath, minimalHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(htmlPath))
            {
                // Create accessibility validator
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Get validation report as string
                string report = validationResult.SaveToString();

                // Write report to a text file
                using (StreamWriter writer = new StreamWriter(resultPath, false))
                {
                    writer.Write(report);
                }

                Console.WriteLine("Validation completed. Report saved to: " + resultPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}