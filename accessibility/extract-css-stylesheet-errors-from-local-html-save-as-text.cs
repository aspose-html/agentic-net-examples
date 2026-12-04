// For supplied local HTML, extract errors with Target.TargetType equal to CSSStyleSheet and save them as Text.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Test</title>
    <link rel=""stylesheet"" href=""style.css"">
</head>
<body>
    <p>Hello World</p>
</body>
</html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create an accessibility validator (validate all technologies)
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);

            // Collect errors where the target type is CSSStyleSheet
            List<string> cssErrors = new List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in result.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                {
                    var error = technique.Error;
                    if (error != null && error.Target != null &&
                        error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.CSSStyleSheet)
                    {
                        cssErrors.Add(error.ErrorMessage);
                    }
                }
            }

            // Save errors to a text file
            string outputPath = "css_errors.txt";
            File.WriteAllText(outputPath, string.Join(Environment.NewLine, cssErrors));

            Console.WriteLine($"Extraction completed. Errors saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}