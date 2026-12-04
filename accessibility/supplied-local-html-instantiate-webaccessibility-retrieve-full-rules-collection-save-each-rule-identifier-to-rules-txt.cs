// For supplied local HTML, instantiate WebAccessibility, retrieve the full Rules collection, and save each rule identifier to rules.txt.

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
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document from file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create WebAccessibility and validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Collect rule identifiers
            var ruleIds = new List<string>();
            foreach (RuleValidationResult detail in validationResult.Details)
            {
                if (detail.Rule != null && !string.IsNullOrEmpty(detail.Rule.Code))
                {
                    ruleIds.Add(detail.Rule.Code);
                }
            }

            // Save rule identifiers to file
            string outputPath = "rules.txt";
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (string id in ruleIds)
                {
                    writer.WriteLine(id);
                }
            }

            Console.WriteLine($"Successfully saved {ruleIds.Count} rule identifiers to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}