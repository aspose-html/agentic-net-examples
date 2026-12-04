// For supplied local HTML, instantiate WebAccessibility, get rule objects for codes "H2" and "H37", and save identifiers to Rules_H2_H37.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "Rules_H2_H37.txt";

            // Ensure the input HTML file exists; create a minimal sample if not
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h2>Header</h2></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize WebAccessibility and validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect rule codes for H2 and H37
            List<string> selectedCodes = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                string code = ruleResult.Rule.Code;
                if (code == "H2" || code == "H37")
                {
                    selectedCodes.Add(code);
                }
            }

            // Save the identifiers to the output file
            File.WriteAllLines(outputPath, selectedCodes);

            Console.WriteLine("Rule identifiers saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}