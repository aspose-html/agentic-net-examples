// Load an HTML file, create the default validator, capture the ValidationResult, and write each message"s rule ID and description to messages.csv.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>");
                }

                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                var document = new Aspose.Html.HTMLDocument(inputPath);
                var validationResult = validator.Validate(document);

                string outputCsv = "messages.csv";
                using (var writer = new System.IO.StreamWriter(outputCsv, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("RuleId,Description");
                    if (!validationResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                        {
                            string ruleId = detail.Rule.Code;
                            string description = detail.Rule.Description?.Replace("\"", "\"\"");
                            writer.WriteLine($"\"{ruleId}\",\"{description}\"");
                        }
                    }
                }

                System.Console.WriteLine($"Validation completed. Results written to {outputCsv}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}