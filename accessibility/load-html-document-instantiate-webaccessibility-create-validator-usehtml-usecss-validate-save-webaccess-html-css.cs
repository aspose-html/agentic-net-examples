// Load an HTML document, instantiate WebAccessibility, create validator with ValidationBuilder.UseHTML and UseCSS, validate, and save to webaccess_html_css.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Accessibility.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Configure ValidationBuilder to use HTML and CSS with all levels
            Aspose.Html.Accessibility.ValidationBuilder builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.UseHTML();
            builder.UseCSS();
            builder.AllLevels();

            // Create validator with the configured builder
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save validation result to file in XML format
            using (StreamWriter sw = new StreamWriter("webaccess_html_css.txt"))
            {
                validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
            }

            Console.WriteLine("Validation completed. Results saved to webaccess_html_css.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}