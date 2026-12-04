// Load an HTML file, configure ValidationBuilder.UseMiddleLevel, validate, and write middle-level results to middle_level.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Accessibility.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>");
            }

            // Create WebAccessibility and configure validator to use middle level
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(builder => builder.UseMiddleLevel());

            // Load HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Save middle-level validation results to file
                using (StreamWriter writer = new StreamWriter("middle_level.txt"))
                {
                    validationResult.SaveTo(writer, ValidationResultSaveFormat.XML);
                }
            }

            Console.WriteLine("Validation completed. Results saved to middle_level.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}