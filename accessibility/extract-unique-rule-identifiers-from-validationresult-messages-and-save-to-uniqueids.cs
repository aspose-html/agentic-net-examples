// For supplied local HTML, iterate over ValidationResult messages, extract unique rule identifiers, and save the list to uniqueIds.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample HTML file if it does not exist
            string htmlPath = "sample.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>");
            }

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator =
                webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Extract unique rule identifiers from failed results
            System.Collections.Generic.HashSet<string> uniqueIds = new System.Collections.Generic.HashSet<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success && ruleResult.Rule != null && !string.IsNullOrEmpty(ruleResult.Rule.Code))
                {
                    uniqueIds.Add(ruleResult.Rule.Code);
                }
            }

            // Save the unique identifiers to a text file
            string outputPath = "uniqueIds.txt";
            System.IO.File.WriteAllLines(outputPath, uniqueIds);
            System.Console.WriteLine($"Saved {uniqueIds.Count} unique rule IDs to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}