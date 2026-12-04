// Load an HTML document, configure ValidationBuilder.UseHighestLevel and SetHTMLTags("form"), validate, and save report to highest_form.txt.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a form
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='name'></form></body></html>";

            // Create a WebAccessibility instance
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Configure the validation builder: use highest level and target only <form> tags
            Aspose.Html.Accessibility.ValidationBuilder builder = Aspose.Html.Accessibility.ValidationBuilder.All
                .UseHighestLevel()
                .SetHTMLTags("form");

            // Create the validator with the configured builder
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder);

            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Perform accessibility validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Save the validation report to a text file
                using (StreamWriter writer = new StreamWriter("highest_form.txt"))
                {
                    validationResult.SaveTo(writer);
                }

                // Output basic result information
                Console.WriteLine("Validation completed. Success: " + validationResult.Success);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}