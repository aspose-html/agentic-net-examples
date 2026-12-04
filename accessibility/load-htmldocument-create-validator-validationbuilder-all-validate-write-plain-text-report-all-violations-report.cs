// Load an HTMLDocument, create a validator with ValidationBuilder.All, validate, and write a plain-text report of all violations to report.txt.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create accessibility validator with all rules
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Write plain‑text report
                using (StreamWriter writer = new StreamWriter("report.txt"))
                {
                    if (validationResult.Success)
                    {
                        writer.WriteLine("No accessibility violations found.");
                    }
                    else
                    {
                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                writer.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                                {
                                    Aspose.Html.Accessibility.IError error = technique.Error;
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
                }
            }

            Console.WriteLine("Accessibility validation completed. Report saved to report.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}