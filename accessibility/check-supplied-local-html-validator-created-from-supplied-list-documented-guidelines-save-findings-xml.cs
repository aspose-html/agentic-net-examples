// Check supplied local HTML with a validator created from a supplied list of documented guidelines and save the findings as XML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths and guideline identifiers
            string inputHtmlPath = "sample.html";
            string outputXmlPath = "validation_report.xml";
            string principleCode = "WCAG2.0"; // example principle code
            string guidelineCode = "1.1.1";   // example guideline code

            // Ensure sample HTML file exists (create minimal content if missing)
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>");
            }

            // Initialize WebAccessibility and obtain specific guideline
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple(principleCode);
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline(guidelineCode);

            // Create validator for the selected guideline
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Save validation results as XML
                using (StreamWriter writer = new StreamWriter(outputXmlPath))
                {
                    validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                }

                // Optional: output summary to console
                Console.WriteLine($"Validation completed. Success: {validationResult.Success}");
                Console.WriteLine($"Report saved to: {Path.GetFullPath(outputXmlPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during validation:");
            Console.WriteLine(ex.Message);
        }
    }
}