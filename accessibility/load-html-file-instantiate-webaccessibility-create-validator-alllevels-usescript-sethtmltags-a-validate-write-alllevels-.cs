// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.AllLevels, UseScript, SetHTMLTags("a"), validate, and write to alllevels_anchor.txt.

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
            // Prepare a minimal HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><a href=\"https://example.com\">Example Link</a></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create WebAccessibility and configure the validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
                builder.AllLevels()
                       .UseScript()
                       .SetHTMLTags(new string[] { "a" })
            );

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Write validation result to a text file
            string outputPath = "alllevels_anchor.txt";
            File.WriteAllText(outputPath, validationResult.SaveToString());

            Console.WriteLine("Validation completed. Results saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}