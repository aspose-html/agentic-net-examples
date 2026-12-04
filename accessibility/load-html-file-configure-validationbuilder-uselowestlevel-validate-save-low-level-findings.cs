// Load an HTML file, configure ValidationBuilder.UseLowestLevel, validate, and save low-level findings to lowest_level.txt.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a validator with lowest level validation for HTML
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(builder => builder.UseHTML().UseLowestLevel());

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Save the validation report to a text file
            string outputPath = "lowest_level.txt";
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                validationResult.SaveTo(writer);
            }

            Console.WriteLine("Validation completed. Report saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}