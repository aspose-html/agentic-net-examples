// Create WebAccessibility, build validator for rule list {"H2","H37"} using ValidationBuilder.All, validate Sample.html, and save formatted report to ReportRules_H2_H37.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure sample HTML file exists
            string inputPath = "Sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h2>Heading</h2><p>Paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Initialize WebAccessibility and create validator for all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Prepare report for specific rules
            string[] targetRuleCodes = new string[] { "H2", "H37" };
            StringBuilder reportBuilder = new StringBuilder();
            reportBuilder.AppendLine("Accessibility Validation Report");
            reportBuilder.AppendLine($"File: {Path.GetFullPath(inputPath)}");
            reportBuilder.AppendLine($"Overall Success: {validationResult.Success}");
            reportBuilder.AppendLine();

            foreach (RuleValidationResult detail in validationResult.Details)
            {
                if (Array.IndexOf(targetRuleCodes, detail.Rule.Code) >= 0)
                {
                    reportBuilder.AppendLine($"Rule: {detail.Rule.Code} - {detail.Rule.Description}");
                    reportBuilder.AppendLine($"Success: {detail.Success}");
                    if (!detail.Success)
                    {
                        foreach (ITechniqueResult techResult in detail.Errors)
                        {
                            IError error = techResult.Error;
                            reportBuilder.AppendLine($"  Error: {error.ErrorMessage}");
                            if (error.Target.TargetType == TargetTypes.HTMLElement)
                            {
                                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                reportBuilder.AppendLine($"    Element: {element.OuterHTML}");
                            }
                        }
                    }
                    reportBuilder.AppendLine();
                }
            }

            // Save report to file
            string outputPath = "ReportRules_H2_H37.txt";
            File.WriteAllText(outputPath, reportBuilder.ToString());

            Console.WriteLine($"Validation completed. Report saved to {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}