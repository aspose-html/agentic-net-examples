// Load an HTML document, validate, extract technique result messages and their associated rule codes, and write to technique_by_rule.txt.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var validationResult = validator.Validate(document);
                string outputPath = "technique_by_rule.txt";
                using (var writer = new System.IO.StreamWriter(outputPath, false))
                {
                    foreach (var ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (var technique in ruleResult.Errors)
                            {
                                string ruleCode = ruleResult.Rule.Code;
                                string errorMessage = technique.Error.ErrorMessage;
                                writer.WriteLine($"{ruleCode}: {errorMessage}");
                            }
                        }
                    }
                }
                System.Console.WriteLine($"Technique results written to {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}