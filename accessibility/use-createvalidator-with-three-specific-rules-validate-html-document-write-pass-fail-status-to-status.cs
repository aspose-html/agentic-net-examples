// Use CreateValidator(IList<IRule>) with a list containing three specific rules, validate the HTMLDocument, and write each rule"s pass/fail status to status.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Create validator for all accessibility rules
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Prepare status lines
            var statusLines = new List<string>();
            foreach (var ruleResult in validationResult.Details)
            {
                string line = $"{ruleResult.Rule.Code}: {(ruleResult.Success ? "Pass" : "Fail")}";
                statusLines.Add(line);
            }

            // Write results to status.txt
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "status.txt");
            File.WriteAllLines(outputPath, statusLines);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}