// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.AllLevels and UseScript, validate, and save to alllevels_webaccess_script.txt.

using System;
using System.IO;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize WebAccessibility and create validator with UseScript and AllLevels
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(b => b.UseScript().AllLevels());

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Save validation result to file
                string outputPath = "alllevels_webaccess_script.txt";
                string report = validationResult.SaveToString();
                File.WriteAllText(outputPath, report);
            }

            Console.WriteLine("Validation completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}