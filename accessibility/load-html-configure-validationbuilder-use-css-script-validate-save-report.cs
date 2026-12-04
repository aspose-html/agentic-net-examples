// Load an HTML file, configure ValidationBuilder to use CSS and Script technologies, validate, and save report to css_script_report.txt.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title><style>body {font-family:Arial;}</style><script>console.log('test');</script></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseCSS();
                builder.UseScript();
                builder.AllLevels();
            });

            ValidationResult validationResult = validator.Validate(document);

            string reportPath = "css_script_report.txt";
            using (var writer = new StreamWriter(reportPath, false))
            {
                writer.WriteLine("Validation Success: " + validationResult.Success);
                writer.WriteLine("Report:");
                writer.WriteLine(validationResult.SaveToString());

                if (!validationResult.Success)
                {
                    foreach (RuleValidationResult ruleResult in validationResult.Details)
                    {
                        writer.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                        foreach (ITechniqueResult technique in ruleResult.Errors)
                        {
                            writer.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                        }
                        foreach (ITechniqueResult technique in ruleResult.Warnings)
                        {
                            writer.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                        }
                    }
                }
            }

            Console.WriteLine("Validation completed. Report saved to " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}