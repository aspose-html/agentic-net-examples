// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.AllLevels and UseHTML, validate, and save to alllevels_webaccess_html.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Initialize WebAccessibility and configure validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.ValidationBuilder builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.AllLevels();
            builder.UseHTML();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder);

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Save validation report
                string outputPath = "alllevels_webaccess_html.txt";
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                }

                Console.WriteLine("Validation completed. Report saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}