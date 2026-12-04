// For supplied local HTML, use IRule objects to retrieve rule metadata and save the information as a text report.

using System;
using System.Text;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src='image.png' alt='SampleImage'></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Prepare report
            var reportBuilder = new StringBuilder();

            if (!validationResult.Success)
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        // Retrieve rule metadata
                        string ruleCode = ruleResult.Rule.Code;
                        string ruleDescription = ruleResult.Rule.Description;

                        reportBuilder.AppendLine($"Rule Code: {ruleCode}");
                        reportBuilder.AppendLine($"Description: {ruleDescription}");

                        // Iterate over errors for this rule
                        foreach (var techniqueResult in ruleResult.Errors)
                        {
                            var error = techniqueResult.Error;
                            string message = error.ErrorMessage;

                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                var element = (Aspose.Html.HTMLElement)error.Target.Item;
                                string tagName = element.TagName;
                                string altAttribute = element.GetAttribute("alt");

                                reportBuilder.AppendLine($"  Element: <{tagName}>");
                                reportBuilder.AppendLine($"  Alt Attribute: {altAttribute}");
                                reportBuilder.AppendLine($"  Message: {message}");
                            }
                            else
                            {
                                reportBuilder.AppendLine($"  Message: {message}");
                            }
                        }

                        reportBuilder.AppendLine(new string('-', 40));
                    }
                }
            }
            else
            {
                reportBuilder.AppendLine("Validation succeeded. No accessibility issues found.");
            }

            // Save report to a text file
            string reportPath = "AccessibilityReport.txt";
            File.WriteAllText(reportPath, reportBuilder.ToString());

            Console.WriteLine($"Accessibility report saved to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}