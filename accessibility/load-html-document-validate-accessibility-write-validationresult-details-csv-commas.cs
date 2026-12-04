// Load an HTML document, validate accessibility, and write ValidationResult details to a CSV file with commas.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1><img src=\"image.png\" alt=\"\"></body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare CSV output
            string csvPath = "validation_report.csv";
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(csvPath))
            {
                // Write CSV header
                writer.WriteLine("RuleCode,RuleDescription,RuleSuccess,MessageType,Message");

                // Iterate over rule results
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    // Errors
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        string line = string.Join(",",
                            EscapeCsv(ruleResult.Rule.Code),
                            EscapeCsv(ruleResult.Rule.Description),
                            ruleResult.Success.ToString(),
                            "Error",
                            EscapeCsv(techResult.Error.ErrorMessage));
                        writer.WriteLine(line);
                    }

                    // Warnings
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Warnings)
                    {
                        string line = string.Join(",",
                            EscapeCsv(ruleResult.Rule.Code),
                            EscapeCsv(ruleResult.Rule.Description),
                            ruleResult.Success.ToString(),
                            "Warning",
                            EscapeCsv(techResult.Error.ErrorMessage));
                        writer.WriteLine(line);
                    }
                }
            }

            Console.WriteLine($"Accessibility validation report saved to: {csvPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }

    // Simple CSV escaping
    static string EscapeCsv(string value)
    {
        if (value == null)
            return "";
        if (value.Contains("\"") || value.Contains(","))
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
        return value;
    }
}