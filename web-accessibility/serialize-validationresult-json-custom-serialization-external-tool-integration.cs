// Serialize the ValidationResult to JSON using custom serialization for external tool integration.

using System;
using System.Text.Json.Nodes;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
            // Load HTML document from string (use two-argument constructor)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create accessibility validator with default rule set
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator();

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Build custom JSON representation
                JsonObject jsonRoot = new JsonObject
                {
                    ["Success"] = validationResult.Success
                };

                JsonArray jsonDetails = new JsonArray();

                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    JsonObject jsonRule = new JsonObject
                    {
                        ["RuleCode"] = ruleResult.Rule.Code,
                        ["RuleDescription"] = ruleResult.Rule.Description,
                        ["Success"] = ruleResult.Success
                    };

                    JsonArray jsonErrors = new JsonArray();
                    foreach (ITechniqueResult technique in ruleResult.Errors)
                    {
                        if (technique?.Error != null)
                        {
                            jsonErrors.Add(technique.Error.ErrorMessage);
                        }
                    }
                    jsonRule["Errors"] = jsonErrors;

                    jsonDetails.Add(jsonRule);
                }

                jsonRoot["Details"] = jsonDetails;

                string jsonOutput = jsonRoot.ToJsonString();
                Console.WriteLine(jsonOutput);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}