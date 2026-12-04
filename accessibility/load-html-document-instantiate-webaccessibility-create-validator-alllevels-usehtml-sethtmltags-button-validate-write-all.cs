// Load an HTML document, instantiate WebAccessibility, create validator with ValidationBuilder.AllLevels, UseHTML, SetHTMLTags("button"), validate, and write to alllevels_button.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a button element
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><button>Click me</button></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Initialize WebAccessibility and configure validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.AllLevels();
            builder.UseHTML();
            builder.SetHTMLTags("button");

            var validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Save validation report to file
            string report = validationResult.SaveToString();
            System.IO.File.WriteAllText("alllevels_button.txt", report);

            System.Console.WriteLine("Validation completed. Report saved to alllevels_button.txt");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}