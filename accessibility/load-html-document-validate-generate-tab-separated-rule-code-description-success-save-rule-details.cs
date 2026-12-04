// Load an HTML document, validate, generate a tab-separated file of rule code, description, and success, and save to rule_details.tsv.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML file
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
            string inputPath = "sample.html";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Write results to TSV file
            string outputPath = "rule_details.tsv";
            using (var writer = new System.IO.StreamWriter(outputPath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("Code\tDescription\tSuccess");
                foreach (var ruleResult in validationResult.Details)
                {
                    string code = ruleResult.Rule.Code;
                    string description = ruleResult.Rule.Description;
                    string success = ruleResult.Success.ToString();
                    writer.WriteLine($"{code}\t{description}\t{success}");
                }
            }

            Console.WriteLine($"Validation report saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}