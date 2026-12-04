// For supplied local HTML, embed raw SaveToString output as a JSON string value and save as JSON.

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Aspose.Html.Accessibility;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "report.json";

            // Ensure sample input file exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>", Encoding.UTF8);
            }

            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("utf-8"));
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Perform accessibility validation
            var webAccessibility = new WebAccessibility();
            var validator = webAccessibility.CreateValidator(ValidationBuilder.Default);
            var validationResult = validator.Validate(document);
            string rawReport = validationResult.SaveToString();

            // Embed raw report into JSON
            var jsonObject = new { report = rawReport };
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(outputPath, json, Encoding.UTF8);
            Console.WriteLine($"Accessibility report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}