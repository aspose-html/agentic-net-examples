// Use WebAccessibility.CreateValidator() to obtain the default validator, validate the HTMLDocument, and save the total violation count to summary.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            int totalViolations = 0;
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    totalViolations += ruleResult.Errors.Count;
                }
            }

            System.IO.File.WriteAllText("summary.txt", totalViolations.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}