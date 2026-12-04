// Check image-role emoji labels in supplied local HTML with the documented WCAG validator and save the findings as text.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                // Create a minimal HTML file with an image for demonstration
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><img src=\"emoji.png\" role=\"img\" aria-label=\"smile\"></body></html>");
            }

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the WCAG accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Get the validation report as plain text
            string report = validationResult.SaveToString();

            // Save the report to a text file
            string outputPath = "validation_report.txt";
            File.WriteAllText(outputPath, report);

            Console.WriteLine("Validation report saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}