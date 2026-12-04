// Load an HTML document, validate, extract all RuleValidationResult.Results messages, and write them to all_rule_messages.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";

            // Load the HTML document (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a WebAccessibility instance and validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect all rule result messages
            List<string> messages = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                // Errors
                foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                {
                    if (techResult?.Error != null)
                    {
                        messages.Add(techResult.Error.ErrorMessage);
                    }
                }

                // Warnings
                foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Warnings)
                {
                    if (techResult?.Error != null)
                    {
                        messages.Add(techResult.Error.ErrorMessage);
                    }
                }
            }

            // Write messages to a text file
            File.WriteAllLines("all_rule_messages.txt", messages);
            Console.WriteLine("Validation messages have been written to all_rule_messages.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}