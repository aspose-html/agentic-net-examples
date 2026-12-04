// Validate HTML documents retrieved from a remote URL by loading the URL content into the validator.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            List<string> urls = new List<string> { "https://example.com" };
            string outputDir = "ValidationResults";
            Directory.CreateDirectory(outputDir);

            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            int index = 1;
            foreach (string url in urls)
            {
                using (HTMLDocument document = new HTMLDocument(url))
                {
                    ValidationResult validationResult = validator.Validate(document);
                    string outputPath = Path.Combine(outputDir, $"validation_result_{index}.xml");
                    string resultString = validationResult.SaveToString();
                    File.WriteAllText(outputPath, resultString);

                    if (!validationResult.Success)
                    {
                        Console.WriteLine($"Validation failed for {url}. See {outputPath}");
                        foreach (RuleValidationResult detail in validationResult.Details)
                        {
                            Console.WriteLine($"Rule: {detail.Rule.Code} - {detail.Rule.Description}, Success: {detail.Success}");
                            foreach (ITechniqueResult technique in detail.Errors)
                            {
                                Console.WriteLine($"Error: {technique.Error.ErrorMessage}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Validation succeeded for {url}. Report saved to {outputPath}");
                    }
                }
                index++;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}