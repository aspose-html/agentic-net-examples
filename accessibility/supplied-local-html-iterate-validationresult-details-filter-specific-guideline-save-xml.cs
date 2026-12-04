// For supplied local HTML, iterate ValidationResult.Details, filter for a specific guideline and save the results as an XML file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path (create a minimal sample if it does not exist)
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Output XML report path
            string outputPath = "validation_result.xml";

            // Specify the principle and guideline to filter (example codes)
            string principleCode = "WCAG2AA";
            string guidelineCode = "1.1.1";

            // Initialize WebAccessibility and obtain the specific guideline
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple(principleCode);
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline(guidelineCode);

            // Create a validator for the selected guideline
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Optionally iterate details (e.g., to log failed rules)
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        Console.WriteLine($"Rule failed: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            Console.WriteLine($"  Technique error: {techResult.Error.ErrorMessage}");
                        }
                    }
                }

                // Save validation result as XML
                using (StringWriter sw = new StringWriter())
                {
                    validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                    File.WriteAllText(outputPath, sw.ToString());
                }
            }

            Console.WriteLine($"Validation report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}