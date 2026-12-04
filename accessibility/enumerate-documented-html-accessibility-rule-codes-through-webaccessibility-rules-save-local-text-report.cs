// Enumerate the documented HTML accessibility rule codes through WebAccessibility.Rules and save a local text report.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Build report with rule codes
            var sb = new System.Text.StringBuilder();
            foreach (var ruleResult in validationResult.Details)
            {
                sb.AppendLine(ruleResult.Rule.Code);
            }

            // Save report to file
            string reportPath = "AccessibilityRulesReport.txt";
            System.IO.File.WriteAllText(reportPath, sb.ToString());

            System.Console.WriteLine("Accessibility rule codes report saved to: " + reportPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}