// Load an HTMLDocument, create a validator for a single IRule, validate, and output the specific rule"s result to single.txt.

using System;

namespace Example
{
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

                if (validationResult.Details != null && validationResult.Details.Count > 0)
                {
                    var ruleResult = validationResult.Details[0];
                    var rule = ruleResult.Rule;

                    string output = $"Rule Code: {rule.Code}{Environment.NewLine}" +
                                    $"Description: {rule.Description}{Environment.NewLine}" +
                                    $"Success: {ruleResult.Success}";

                    System.IO.File.WriteAllText("single.txt", output);
                }
                else
                {
                    System.IO.File.WriteAllText("single.txt", "No rule results.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}