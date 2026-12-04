// For supplied local HTML, use Guideline objects to list all guidelines under a principle and save them as a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal local HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Get a specific principle (replace with a valid principle code if needed)
            var principle = webAccessibility.Rules.GetPrinciple("PrincipleCode");
            if (principle == null)
            {
                Console.WriteLine("Principle not found.");
                return;
            }

            // Collect all guidelines under the principle
            var guidelinesList = new List<object>();
            foreach (var guideline in principle.GetGuidelines())
            {
                guidelinesList.Add(new
                {
                    Code = guideline.Code,
                    Description = guideline.Description
                });
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(guidelinesList, new JsonSerializerOptions { WriteIndented = true });
            string jsonPath = "guidelines.json";
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Guidelines saved to {jsonPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}