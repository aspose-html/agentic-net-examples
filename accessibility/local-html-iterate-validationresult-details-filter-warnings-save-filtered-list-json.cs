// For supplied local HTML, iterate ValidationResult.Details, filter for warnings only and save the filtered list as a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

public class WarningInfo
{
    public string RuleCode { get; set; }
    public string RuleDescription { get; set; }
    public string Message { get; set; }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputDirectory = "Input";
            System.IO.Directory.CreateDirectory(inputDirectory);
            string inputPath = Path.Combine(inputDirectory, "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load document and validate
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Collect warnings
            List<WarningInfo> warnings = new List<WarningInfo>();
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult warning in detail.Warnings)
                {
                    WarningInfo info = new WarningInfo
                    {
                        RuleCode = detail.Rule.Code,
                        RuleDescription = detail.Rule.Description,
                        Message = warning.Error.ErrorMessage
                    };
                    warnings.Add(info);
                }
            }

            // Serialize warnings to JSON
            string json = System.Text.Json.JsonSerializer.Serialize(warnings, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            // Save JSON file
            string outputDirectory = "Output";
            System.IO.Directory.CreateDirectory(outputDirectory);
            string outputPath = Path.Combine(outputDirectory, "warnings.json");
            System.IO.File.WriteAllText(outputPath, json);

            Console.WriteLine("Warnings have been saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}