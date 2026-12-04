// For supplied local HTML, instantiate WebAccessibility, retrieve criterion "1.2.1" Description, and save to Criterion1_2_1Text.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths
            string inputPath = "sample.html";
            string outputPath = "Criterion1_2_1Text.txt";

            // Ensure the input HTML file exists; create a minimal one if needed
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Instantiate WebAccessibility and create a validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Retrieve the description of criterion "1.2.1"
            string description = null;
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (ruleResult.Rule != null && ruleResult.Rule.Code == "1.2.1")
                {
                    description = ruleResult.Rule.Description;
                    break;
                }
            }

            if (description == null)
            {
                description = "Criterion 1.2.1 not found.";
            }

            // Save the description to a text file
            File.WriteAllText(outputPath, description);

            Console.WriteLine("Description saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}