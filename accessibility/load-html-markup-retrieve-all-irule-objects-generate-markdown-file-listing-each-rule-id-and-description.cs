// Load HTML markup, retrieve all IRule objects, and generate a markdown file listing each rule"s ID and description.

using System;
using System.Text;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML markup
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";

            // Load HTML document (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Create default accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator();

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Build markdown content
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Accessibility Rules");
            foreach (var ruleResult in validationResult.Details)
            {
                Aspose.Html.Accessibility.IRule rule = ruleResult.Rule;
                sb.AppendLine($"- **{rule.Code}**: {rule.Description}");
            }

            // Write markdown to file
            string outputPath = "rules.md";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Markdown file generated at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}