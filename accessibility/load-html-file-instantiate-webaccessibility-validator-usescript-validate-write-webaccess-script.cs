// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.UseScript, validate, and write to webaccess_script.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><script>console.log('test');</script></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Initialize WebAccessibility
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

                // Create validator that validates only script (with all levels)
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(b => b.UseScript().AllLevels());

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Save validation result to XML file
                using (StreamWriter writer = new StreamWriter("webaccess_script.txt"))
                {
                    validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                }
            }

            Console.WriteLine("Validation completed. Results saved to webaccess_script.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}