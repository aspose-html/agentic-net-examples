// For supplied local HTML, list each rule code, description, and success, and save the list as XML.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample inline HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";

            // Create a WebAccessibility instance and a validator for all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Validate the inline HTML document
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var validationResult = validator.Validate(document);

                // Output the validation report as XML to console
                using (var sw = new StringWriter())
                {
                    validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                    Console.WriteLine("Validation XML Report:");
                    Console.WriteLine(sw.ToString());
                }

                // If validation failed, list rule details
                if (!validationResult.Success)
                {
                    foreach (var detail in validationResult.Details)
                    {
                        Console.WriteLine($"Rule: {detail.Rule.Code} - {detail.Rule.Description}, Success: {detail.Success}");
                        foreach (var technique in detail.Errors)
                        {
                            Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                        }
                    }
                }
            }

            // List of URLs to validate
            var urls = new List<string>
            {
                "https://example.com",
                "https://example.org"
            };

            // Ensure output directory exists
            string outputDir = "ValidationResults";
            Directory.CreateDirectory(outputDir);

            // Validate each URL and save the XML report to a file
            int index = 1;
            foreach (var url in urls)
            {
                using (var document = new Aspose.Html.HTMLDocument(url))
                {
                    var validationResult = validator.Validate(document);
                    string outputPath = Path.Combine(outputDir, $"validation_result_{index}.xml");

                    using (var sw = new StringWriter())
                    {
                        validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                        File.WriteAllText(outputPath, sw.ToString());
                    }

                    Console.WriteLine($"Saved validation result for {url} to {outputPath}");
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