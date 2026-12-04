// Load an HTML file, configure ValidationBuilder.UseMiddleLevel and UseScript, validate, and save report to middle_script.txt.

using System;
using System.IO;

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
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a WebAccessibility instance
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Configure the validator: use middle level and script validation
            var validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseMiddleLevel();
                builder.UseScript();
            });

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save the validation report to a text file
            using (var writer = new StreamWriter("middle_script.txt"))
            {
                validationResult.SaveTo(writer);
            }

            Console.WriteLine("Validation completed. Report saved to middle_script.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}