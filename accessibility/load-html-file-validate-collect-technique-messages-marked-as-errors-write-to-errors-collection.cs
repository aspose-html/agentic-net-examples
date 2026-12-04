// Load an HTML file, validate, collect all technique messages marked as errors, and write them to errors_collection.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a validator with all rules and all levels
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All.AllLevels();
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect error messages from technique results
            var errorMessages = new System.Collections.Generic.List<string>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                {
                    if (techniqueResult != null && techniqueResult.Error != null)
                    {
                        errorMessages.Add(techniqueResult.Error.ErrorMessage);
                    }
                }
            }

            // Write errors to a text file
            string outputPath = "errors_collection.txt";
            System.IO.File.WriteAllLines(outputPath, errorMessages);

            Console.WriteLine($"Validation completed. Errors written to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}