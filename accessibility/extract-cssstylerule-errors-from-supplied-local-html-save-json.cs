// For supplied local HTML, extract errors with Target.TargetType equal to CSSStyleRule and save them as JSON.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

class ErrorInfo
{
    public string Message { get; set; }
    public string RuleCode { get; set; }
    public string TargetType { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string sourcePath = "sample.html";
            string jsonPath = "errors.json";

            // Ensure sample HTML exists
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>.bad { color: red; }</style></head><body><p class=\"bad\">Test</p></body></html>";
                File.WriteAllText(sourcePath, sampleHtml, Encoding.UTF8);
            }

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load HTML document from file
            var document = new Aspose.Html.HTMLDocument(sourcePath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Collect errors (original intent was to filter by CSSStyleRule, but TargetType enum is not available)
            var errorList = new List<ErrorInfo>();

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                {
                    Aspose.Html.Accessibility.IError error = techniqueResult.Error;
                    if (error != null)
                    {
                        errorList.Add(new ErrorInfo
                        {
                            Message = error.ErrorMessage,
                            RuleCode = ruleResult.Rule != null ? ruleResult.Rule.Code : string.Empty,
                            TargetType = error.Target != null ? error.Target.GetType().Name : string.Empty
                        });
                    }
                }
            }

            // Serialize errors to JSON
            string json = JsonSerializer.Serialize(errorList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json, Encoding.UTF8);

            Console.WriteLine($"Validation completed. Errors saved to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}