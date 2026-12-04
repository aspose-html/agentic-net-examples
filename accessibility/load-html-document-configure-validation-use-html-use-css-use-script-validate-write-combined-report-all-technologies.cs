// Load an HTML document, configure ValidationBuilder.UseHTML, UseCSS, UseScript, validate, and write combined report to all_technologies.txt.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure validation builder to use HTML, CSS, and Script with a level
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.ValidationBuilder builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.UseHTML();
            builder.UseCSS();
            builder.UseScript();
            builder.UseHighestLevel();

            // Create validator with the configured builder
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save combined report to file
            string report = validationResult.SaveToString();
            File.WriteAllText("all_technologies.txt", report);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}