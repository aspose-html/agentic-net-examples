// Save validation results to a JSON file for later analysis and integration with reporting tools.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML into a document (use two‑argument constructor for inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create an accessibility validator with default rule set
            var validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

            // Perform validation
            var validationResult = validator.Validate(document);

            // Build a serializable report
            var ruleInfos = new System.Collections.Generic.List<RuleInfo>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                var ruleInfo = new RuleInfo
                {
                    Code = ruleResult.Rule.Code,
                    Description = ruleResult.Rule.Description,
                    Success = ruleResult.Success,
                    Errors = new System.Collections.Generic.List<string>()
                };

                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                {
                    if (technique.Error != null)
                    {
                        ruleInfo.Errors.Add(technique.Error.ErrorMessage);
                    }
                }

                ruleInfos.Add(ruleInfo);
            }

            var report = new ValidationReport { Rules = ruleInfos };

            // Serialize to JSON
            string json = System.Text.Json.JsonSerializer.Serialize(
                report,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string jsonPath = "validation_report.json";
            System.IO.File.WriteAllText(jsonPath, json);

            System.Console.WriteLine("Validation report saved to " + jsonPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Helper classes for JSON serialization
public class RuleInfo
{
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Success { get; set; }
    public System.Collections.Generic.List<string> Errors { get; set; }
}

public class ValidationReport
{
    public System.Collections.Generic.List<RuleInfo> Rules { get; set; }
}