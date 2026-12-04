// For supplied local HTML, iterate over ValidationResult messages, extract messages containing the word "contrast", and save them to contrastIssues.txt.

using System;
using System.Collections.Generic;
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
            // Path to the local HTML file
            string inputHtmlPath = "sample.html";

            // Ensure the sample file exists (create minimal content if missing)
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Sample content</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect messages containing the word "contrast"
            List<string> contrastMessages = new List<string>();

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        Aspose.Html.Accessibility.IError error = techResult.Error;
                        string message = error.ErrorMessage;
                        if (message != null && message.IndexOf("contrast", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            contrastMessages.Add(message);
                        }
                    }
                }
            }

            // Save the extracted messages to a text file
            string outputPath = "contrastIssues.txt";
            File.WriteAllLines(outputPath, contrastMessages);

            Console.WriteLine($"Extracted {contrastMessages.Count} contrast issue(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}