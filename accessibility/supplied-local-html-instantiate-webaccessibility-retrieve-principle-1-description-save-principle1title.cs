// For supplied local HTML, instantiate WebAccessibility, retrieve principle "1" Description, and save to Principle1Title.txt.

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
            // Input HTML file path
            string htmlPath = "sample.html";
            // Output text file path
            string outputPath = "Principle1Title.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Instantiate WebAccessibility
            WebAccessibility webAccessibility = new WebAccessibility();

            // Create a validator with the default rule set (All)
            var validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Perform validation (result not used further here)
            ValidationResult validationResult = validator.Validate(document);

            // Retrieve principle "1" description
            var principle = webAccessibility.Rules.GetPrinciple("1");
            string description = principle.Description;

            // Save the description to a text file
            File.WriteAllText(outputPath, description);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}