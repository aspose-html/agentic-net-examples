// Use the validator in an ASP.NET Core controller to check uploaded HTML files for multimedia accessibility before storage.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and storage paths
            string inputPath = "sample.html";
            string storageFolder = "StoredFiles";
            string storedPath = Path.Combine(storageFolder, Path.GetFileName(inputPath));

            // Ensure sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1><img src=\"image.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Ensure storage folder exists
            if (!Directory.Exists(storageFolder))
            {
                Directory.CreateDirectory(storageFolder);
            }

            // Initialize WebAccessibility and obtain the multimedia guideline
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var guideline = webAccessibility.Rules.GetPrinciple("Multimedia").GetGuideline("AudioVideo");

            // Create validator with all validation levels
            var validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Check validation outcome
            if (!validationResult.Success)
            {
                Console.WriteLine("Accessibility validation failed. Details:");
                foreach (var ruleResult in validationResult.Details)
                {
                    Console.WriteLine($"Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                    foreach (var technique in ruleResult.Errors)
                    {
                        Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }
                    foreach (var technique in ruleResult.Warnings)
                    {
                        Console.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                    }
                }
                Console.WriteLine("File will not be stored due to accessibility issues.");
            }
            else
            {
                // Store the validated file
                File.Copy(inputPath, storedPath, overwrite: true);
                Console.WriteLine($"File validated successfully and stored at: {storedPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}