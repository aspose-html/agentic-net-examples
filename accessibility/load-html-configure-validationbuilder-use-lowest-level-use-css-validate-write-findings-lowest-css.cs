// Load an HTML file, configure ValidationBuilder.UseLowestLevel and UseCSS, validate, and write findings to lowest_css.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create validator with lowest level and CSS checks
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(
                builder => builder.UseLowestLevel().UseCSS());

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write findings to file
            string outputPath = "lowest_css.txt";
            using (var writer = new StreamWriter(outputPath))
            {
                if (validationResult.Success)
                {
                    writer.WriteLine("Validation succeeded. No issues found.");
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
                                writer.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                            }
                            foreach (Aspose.Html.Accessibility.ITechniqueResult warning in ruleResult.Warnings)
                            {
                                writer.WriteLine($"  Warning: {warning.Error.ErrorMessage}");
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Validation report written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}