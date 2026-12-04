// Create a static AccessibilityValidator instance and reuse it to validate multiple HTML files efficiently.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Create a single AccessibilityValidator instance
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Define HTML files to validate
            string[] htmlFiles = new string[] { "sample1.html", "sample2.html" };

            // Ensure sample files exist
            foreach (var filePath in htmlFiles)
            {
                if (!File.Exists(filePath))
                {
                    string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                    File.WriteAllText(filePath, sampleContent);
                }
            }

            // Validate each file using the shared validator
            foreach (var filePath in htmlFiles)
            {
                var document = new Aspose.Html.HTMLDocument(filePath);
                ValidationResult validationResult = validator.Validate(document);

                if (validationResult.Success)
                {
                    System.Console.WriteLine($"[PASS] {filePath}");
                }
                else
                {
                    System.Console.WriteLine($"[FAIL] {filePath}");
                    foreach (RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (ITechniqueResult techniqueResult in ruleResult.Errors)
                            {
                                System.Console.WriteLine($"  Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                                System.Console.WriteLine($"    Error: {techniqueResult.Error.ErrorMessage}");
                            }
                        }
                    }
                }

                // Dispose the document if needed
                if (document is IDisposable disposableDoc)
                {
                    disposableDoc.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}