// Load an HTML document, validate, list each Rule.Code with its technique warning messages, and save to detailed_warnings.txt.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML content
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
                // Load HTML document from string
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
                // Create accessibility validator with all rules
                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                // Perform validation
                var validationResult = validator.Validate(document);
                // Output file path
                string outputPath = "detailed_warnings.txt";
                // Write warnings to file
                using (var writer = new System.IO.StreamWriter(outputPath, false, System.Text.Encoding.UTF8))
                {
                    if (!validationResult.Success)
                    {
                        foreach (var ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                writer.WriteLine($"Rule: {ruleResult.Rule.Code}");
                                foreach (var techResult in ruleResult.Errors)
                                {
                                    string message = techResult.Error.ErrorMessage;
                                    writer.WriteLine($"  Warning: {message}");
                                }
                            }
                        }
                    }
                    else
                    {
                        writer.WriteLine("No accessibility warnings found.");
                    }
                }
                System.Console.WriteLine($"Accessibility validation completed. Details saved to {outputPath}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}