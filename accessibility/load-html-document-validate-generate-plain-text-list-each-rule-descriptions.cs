// Load an HTML document, validate, generate a plain-text list of each Rule.Description, and save to rule_descriptions.txt.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator for all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect rule descriptions
            var descriptions = new System.Collections.Generic.List<string>();
            foreach (var ruleResult in validationResult.Details)
            {
                if (ruleResult.Rule != null && !string.IsNullOrEmpty(ruleResult.Rule.Description))
                {
                    descriptions.Add(ruleResult.Rule.Description);
                }
            }

            // Save descriptions to a text file
            System.IO.File.WriteAllLines("rule_descriptions.txt", descriptions);
            System.Console.WriteLine("Rule descriptions saved to rule_descriptions.txt");
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}