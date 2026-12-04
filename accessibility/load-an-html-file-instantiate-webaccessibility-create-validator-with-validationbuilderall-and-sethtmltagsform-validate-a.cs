// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.All and SetHTMLTags("form"), validate, and write to all_form.txt.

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
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><form><input type='text' name='name'></form></body></html>");
            }

            // Load HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Set up accessibility validator for <form> tags
            WebAccessibility webAccessibility = new WebAccessibility();
            ValidationBuilder builder = ValidationBuilder.All;
            builder.SetHTMLTags("form");
            AccessibilityValidator validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Save validation report to file
            string outputPath = "all_form.txt";
            File.WriteAllText(outputPath, validationResult.SaveToString());

            Console.WriteLine("Validation completed. Report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}