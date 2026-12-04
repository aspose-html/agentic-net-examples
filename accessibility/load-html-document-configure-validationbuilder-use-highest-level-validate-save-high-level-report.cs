// Load an HTML document, configure ValidationBuilder.UseHighestLevel, validate, and save high-level report to highest_level.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(builder => { builder.UseHighestLevel(); });

            var validationResult = validator.Validate(document);
            string report = validationResult.SaveToString();

            File.WriteAllText("highest_level.txt", report);
            Console.WriteLine("Validation completed. Report saved to highest_level.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}