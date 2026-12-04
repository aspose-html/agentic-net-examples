// Load an HTML file, set ValidationBuilder.SetHTMLTags("table","th","td"), validate, and write table-related findings to table_tags.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "table_tags.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
<tr><th>Header</th></tr>
<tr><td>Data</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure validation (use all rules)
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;

            // Create validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect table-related findings
            List<string> lines = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                    {
                        if (technique.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                        {
                            Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)technique.Error.Target.Item;
                            string tag = element.TagName?.ToLowerInvariant();
                            if (tag == "table" || tag == "th" || tag == "td")
                            {
                                string line = $"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}";
                                line += Environment.NewLine + $"Error: {technique.Error.ErrorMessage}";
                                line += Environment.NewLine + $"Element: {element.OuterHTML}";
                                lines.Add(line);
                            }
                        }
                    }
                }
            }

            // Write findings to file
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Validation completed. Table-related findings written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}