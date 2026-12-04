// Load an HTML file, execute WebAccessibility.CreateValidator validation, and write ValidationResult details to a plain text file preserving order.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "validation_report.txt";

            // Ensure a sample HTML file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create the accessibility validator
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Write validation details to a plain text file preserving order
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputPath, false))
                {
                    writer.WriteLine("Accessibility Validation Report");
                    writer.WriteLine($"Source: {inputPath}");
                    writer.WriteLine($"Success: {validationResult.Success}");
                    writer.WriteLine();

                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        writer.WriteLine($"Rule Code: {ruleResult.Rule.Code}");
                        writer.WriteLine($"Description: {ruleResult.Rule.Description}");
                        writer.WriteLine($"Success: {ruleResult.Success}");

                        if (!ruleResult.Success)
                        {
                            // Write each error message
                            foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                            {
                                Aspose.Html.Accessibility.IError error = technique.Error;
                                writer.WriteLine($"  Error: {error.ErrorMessage}");
                            }
                        }

                        writer.WriteLine(); // Separate rules
                    }
                }

                Console.WriteLine($"Validation report written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}