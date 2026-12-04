// Load an HTMLDocument, validate using a validator created for a single rule, and record whether the rule passed in result.txt.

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

            var principle = webAccessibility.Rules.GetPrinciple("WCAG2AA");
            var guideline = principle.GetGuideline("1.1.1");

            var validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            var validationResult = validator.Validate(document);

            bool passed = validationResult.Success;

            string resultPath = "result.txt";
            System.IO.File.WriteAllText(resultPath, passed ? "Rule passed" : "Rule failed");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}