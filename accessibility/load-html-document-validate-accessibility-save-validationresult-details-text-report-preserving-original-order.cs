// Load an HTML document, validate accessibility, and save ValidationResult details as a text report preserving original order.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1><img src=\"missing.png\" alt=\"\" /></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare report
            string reportPath = "validation_report.txt";
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                if (!validationResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            writer.WriteLine($"{ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                            {
                                Aspose.Html.Accessibility.IError error = techniqueResult.Error;
                                writer.WriteLine($"  Error: {error.ErrorMessage}");
                                if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                    writer.WriteLine($"    Element: {element.OuterHTML}");
                                }
                            }
                        }
                    }
                }
                else
                {
                    writer.WriteLine("No accessibility issues found.");
                }
            }

            Console.WriteLine($"Accessibility validation completed. Report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}