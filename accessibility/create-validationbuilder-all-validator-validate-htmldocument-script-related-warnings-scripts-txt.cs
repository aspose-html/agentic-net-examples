// Create a validator with ValidationBuilder.All, validate the HTMLDocument, and record any script-related warnings to scripts.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a script element
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><script>var x = 1;</script></body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create validator with all technologies (HTML, CSS, Script)
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare to record script-related warnings
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter("scripts.txt"))
            {
                if (!validationResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                            {
                                Aspose.Html.Accessibility.IError error = technique.Error;
                                if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                    if (element.TagName.Equals("script", StringComparison.OrdinalIgnoreCase))
                                    {
                                        writer.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                                        writer.WriteLine($"Error: {error.ErrorMessage}");
                                        writer.WriteLine($"Element: {element.OuterHTML}");
                                        writer.WriteLine();
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    writer.WriteLine("No validation errors detected.");
                }
            }

            Console.WriteLine("Validation completed. Script warnings (if any) have been written to scripts.txt.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}