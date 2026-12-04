// Check form-control title attributes in supplied local HTML with the documented WCAG validator and save the findings as text.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                                    "<input type=\"text\" class=\"form-control\" title=\"Sample title\" />" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect validation findings
            var sb = new StringBuilder();
            if (!validationResult.Success)
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        sb.AppendLine($"{ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                        foreach (var techResult in ruleResult.Errors)
                        {
                            var error = techResult.Error;
                            sb.AppendLine($"  Error: {error.ErrorMessage}");
                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                var element = (Aspose.Html.HTMLElement)error.Target.Item;
                                sb.AppendLine($"  Element: {element.OuterHTML}");
                            }
                        }
                    }
                }
            }
            else
            {
                sb.AppendLine("No accessibility issues found.");
            }

            // Save the report to a text file
            string outputPath = "validation_report.txt";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Validation report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}