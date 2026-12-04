// Load HTML markup, create the default validator, count total violations, and save the count to count.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var validationResult = validator.Validate(document);

            int totalViolations = 0;
            foreach (var ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    totalViolations += ruleResult.Errors.Count;
                    totalViolations += ruleResult.Warnings.Count;
                }
            }

            System.IO.File.WriteAllText("count.txt", totalViolations.ToString());
            System.Console.WriteLine("Total violations: " + totalViolations);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}