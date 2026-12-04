// Load an HTML file, instantiate WebAccessibility, use CreateValidator with ValidationBuilder.UseHTML and UseCSS, validate, and write to html_css_builder.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Set up accessibility validator with HTML and CSS checks
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseHTML();
                builder.UseCSS();
                builder.AllLevels();
            });

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write validation report to file
            string outputPath = "html_css_builder.txt";
            System.IO.File.WriteAllText(outputPath, validationResult.SaveToString());

            // Optional: output result to console
            if (validationResult.Success)
            {
                Console.WriteLine("Validation succeeded. Report saved to " + outputPath);
            }
            else
            {
                Console.WriteLine("Validation failed. Report saved to " + outputPath);
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        Console.WriteLine($"{ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            Console.WriteLine($"  Error: {techResult.Error.ErrorMessage}");
                        }
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}