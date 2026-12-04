// For supplied local HTML, use WebAccessibility.Rules to find a rule with a specific identifier, create a validator for that rule, validate, and save the result to singleResult.txt.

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
            // Prepare a minimal HTML file if it does not exist
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlPath, minimalHtml);
            }

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Locate a specific principle and guideline (replace with actual codes as needed)
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("WCAG2AA");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.1");

            // Create a validator for the selected guideline with all validation levels
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save validation result to a text file
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter("singleResult.txt"))
            {
                validationResult.SaveTo(writer);
            }

            // Optional: output success status
            Console.WriteLine("Validation completed. Success: " + validationResult.Success);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}