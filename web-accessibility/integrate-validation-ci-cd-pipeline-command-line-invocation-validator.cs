// Integrate the validation step into a CI/CD pipeline using a command‑line invocation of the validator.

using System;

namespace AsposeHtmlAccessibilityValidator
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = args.Length > 0 ? args[0] : "sample.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllText(
                        inputPath,
                        "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>"
                    );
                }

                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                var document = new Aspose.Html.HTMLDocument(inputPath);
                var validationResult = validator.Validate(document);

                if (validationResult.Success)
                {
                    System.Console.WriteLine("Accessibility validation succeeded.");
                }
                else
                {
                    System.Console.WriteLine("Accessibility validation failed. Details:");
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        System.Console.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");

                        foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                        {
                            System.Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                        }

                        foreach (Aspose.Html.Accessibility.ITechniqueResult warning in ruleResult.Warnings)
                        {
                            System.Console.WriteLine($"  Warning: {warning.Error.ErrorMessage}");
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}