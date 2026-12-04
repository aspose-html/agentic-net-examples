// Create a PowerShell script that loads the .NET library, validates an HTML file, and prints JSON results.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class ResultDto
{
    public bool Success { get; set; }
    public List<RuleDto> Details { get; set; }
}

class RuleDto
{
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Success { get; set; }
    public List<string> Errors { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Create accessibility validator
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Build DTO for JSON serialization
            ResultDto resultDto = new ResultDto
            {
                Success = validationResult.Success,
                Details = new List<RuleDto>()
            };

            foreach (RuleValidationResult rule in validationResult.Details)
            {
                RuleDto ruleDto = new RuleDto
                {
                    Code = rule.Rule.Code,
                    Description = rule.Rule.Description,
                    Success = rule.Success,
                    Errors = new List<string>()
                };

                foreach (ITechniqueResult technique in rule.Errors)
                {
                    if (technique != null && technique.Error != null)
                    {
                        ruleDto.Errors.Add(technique.Error.ErrorMessage);
                    }
                }

                resultDto.Details.Add(ruleDto);
            }

            // Serialize to JSON and print
            string json = JsonSerializer.Serialize(resultDto, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}