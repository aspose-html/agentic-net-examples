// For supplied local HTML, create a validator with a custom ValidationBuilder that includes only the first rule from the Rules collection, validate, and write the outcome to firstRuleResult.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var validationResult = validator.Validate(document);

            if (validationResult.Details != null && validationResult.Details.Count > 0)
            {
                var firstRule = validationResult.Details[0];
                string output = $"Rule Code: {firstRule.Rule.Code}\nDescription: {firstRule.Rule.Description}\nSuccess: {firstRule.Success}";
                File.WriteAllText("firstRuleResult.txt", output);
                Console.WriteLine("First rule validation result written to firstRuleResult.txt");
            }
            else
            {
                Console.WriteLine("No validation rules were applied.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}