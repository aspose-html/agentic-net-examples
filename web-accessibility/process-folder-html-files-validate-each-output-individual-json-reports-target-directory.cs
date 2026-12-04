// Process a folder of HTML files, validate each, and output individual JSON reports to a target directory.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "ValidationReports";

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Create validator
                    var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                    // Perform validation
                    ValidationResult validationResult = validator.Validate(document);

                    // Build simple report
                    var report = new
                    {
                        File = Path.GetFileName(htmlPath),
                        Success = validationResult.Success,
                        Rules = validationResult.Details.Select(d => new
                        {
                            Code = d.Rule.Code,
                            Description = d.Rule.Description,
                            RuleSuccess = d.Success,
                            Errors = d.Errors.Select(e => new
                            {
                                Message = e.Error.ErrorMessage,
                                Target = e.Error.Target,
                                Type = e.Error.ErrorTypeName
                            })
                        })
                    };

                    string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".json");
                    File.WriteAllText(outputPath, json);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}