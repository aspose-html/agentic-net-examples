// Iterate through ValidationResult.Details to log each rule identifier and its pass or fail status.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML from string (using two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator for all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Log each rule result
            if (!validationResult.Success)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                {
                    System.Console.WriteLine($"Rule Code: {detail.Rule.Code}");
                    System.Console.WriteLine($"Description: {detail.Rule.Description}");
                    System.Console.WriteLine($"Success: {detail.Success}");
                    System.Console.WriteLine(new string('-', 40));
                }
            }
            else
            {
                System.Console.WriteLine("Validation succeeded with no errors.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}