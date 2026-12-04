// For supplied local HTML, list each IError's ErrorMessage and ErrorTypeName as tab-separated values in a Text file.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Ensure sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Create output directory and file path
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "validation_errors.txt");

            // Create accessibility validator with all rules
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load HTML document and validate
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                ValidationResult validationResult = validator.Validate(document);

                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (RuleValidationResult ruleResult in validationResult.Details)
                    {
                        foreach (ITechniqueResult techResult in ruleResult.Errors)
                        {
                            IError error = techResult.Error;
                            string line = error.ErrorMessage + "\t" + error.ErrorTypeName;
                            writer.WriteLine(line);
                        }
                    }
                }
            }

            Console.WriteLine("Accessibility validation errors written to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}