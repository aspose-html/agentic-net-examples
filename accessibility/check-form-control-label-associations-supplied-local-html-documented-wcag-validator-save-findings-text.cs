// Check form-control label associations in supplied local HTML with the documented WCAG validator and save the findings as text.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "validation_report.txt";

            // Ensure sample HTML exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                                    "<form><input type=\"text\" id=\"name\" /><label for=\"name\">Name</label>" +
                                    "<input type=\"text\" id=\"age\" /><!-- Missing label for age -->" +
                                    "</form></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create WebAccessibility and validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Build report
            StringBuilder reportBuilder = new StringBuilder();

            if (validationResult.Success)
            {
                reportBuilder.AppendLine("Validation succeeded. No issues found.");
            }
            else
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        // Rule information
                        reportBuilder.AppendLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");

                        // Errors for this rule
                        foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                        {
                            Aspose.Html.Accessibility.IError error = technique.Error;
                            reportBuilder.AppendLine($"  Error: {error.ErrorMessage}");

                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                reportBuilder.AppendLine($"  Element: {element.OuterHTML}");
                            }
                        }

                        // Warnings (optional)
                        foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                        {
                            Aspose.Html.Accessibility.IError warning = technique.Error;
                            reportBuilder.AppendLine($"  Warning: {warning.ErrorMessage}");
                        }

                        reportBuilder.AppendLine(); // Blank line between rules
                    }
                }
            }

            // Save report to file
            File.WriteAllText(outputPath, reportBuilder.ToString());

            Console.WriteLine($"Validation report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}