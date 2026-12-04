// For supplied local HTML, calculate percentage of successful rules and write the percentage to a JSON file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            int totalRules = validationResult.Details.Count;
            int successfulRules = 0;
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
            {
                if (detail.Success)
                {
                    successfulRules++;
                }
            }

            double percentage = totalRules > 0 ? (double)successfulRules / totalRules * 100.0 : 0.0;

            var resultObject = new System.Collections.Generic.Dictionary<string, double>
            {
                { "percentage", percentage }
            };
            string json = System.Text.Json.JsonSerializer.Serialize(resultObject);
            string outputPath = "validationResult.json";
            System.IO.File.WriteAllText(outputPath, json);
            System.Console.WriteLine($"Validation percentage saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}