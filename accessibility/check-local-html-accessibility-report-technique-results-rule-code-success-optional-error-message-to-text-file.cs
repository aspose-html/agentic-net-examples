// Check supplied local HTML for accessibility and report each technique result Rule.Code, Success and optional Error.ErrorMessage to a local text file.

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
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Initialize accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Prepare report file
                string reportPath = "validation_report.txt";
                using (var writer = new StreamWriter(reportPath, false))
                {
                    writer.WriteLine("Accessibility Validation Report");
                    writer.WriteLine("Overall Success: " + validationResult.Success);
                    writer.WriteLine();

                    // Iterate over rule results
                    foreach (RuleValidationResult ruleResult in validationResult.Details)
                    {
                        // Iterate over technique errors for each rule
                        foreach (ITechniqueResult techResult in ruleResult.Errors)
                        {
                            string ruleCode = ruleResult.Rule.Code;
                            bool techSuccess = techResult.Success;
                            writer.Write("Rule: " + ruleCode + ", Technique Success: " + techSuccess);
                            if (!techSuccess)
                            {
                                writer.Write(", Message: " + techResult.Error.ErrorMessage);
                            }
                            writer.WriteLine();
                        }
                    }
                }

                Console.WriteLine("Validation report saved to " + reportPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}