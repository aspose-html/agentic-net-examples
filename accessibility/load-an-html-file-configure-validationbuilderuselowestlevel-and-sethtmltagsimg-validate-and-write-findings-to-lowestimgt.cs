// Load an HTML file, configure ValidationBuilder.UseLowestLevel and SetHTMLTags("img"), validate, and write findings to lowest_img.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><img src=\"test.png\" alt=\"Sample Image\" /></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure validation builder
            Aspose.Html.Accessibility.ValidationBuilder builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.UseLowestLevel();
            builder.SetHTMLTags("img");

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("WCAG2AA");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.1.1");
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write findings to file
            string outputPath = "lowest_img.txt";
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                writer.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                                writer.WriteLine($"Error: {techResult.Error.ErrorMessage}");
                                writer.WriteLine($"Element: <{element.TagName}>");
                                writer.WriteLine();
                            }
                        }
                    }
                }
            }

            Console.WriteLine("Validation completed. Results written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}