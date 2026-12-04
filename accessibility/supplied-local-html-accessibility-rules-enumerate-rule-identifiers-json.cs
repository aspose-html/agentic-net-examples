// For supplied local HTML, use AccessibilityRules to enumerate all rule identifiers and save them to a JSON file.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Accessibility;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Initialize WebAccessibility
                WebAccessibility webAccessibility = new WebAccessibility();

                // Enumerate all rule identifiers
                // Passing an empty array to GetRules returns all available rules
                IEnumerable<IRule> allRules = webAccessibility.Rules.GetRules(new string[0]);

                List<string> ruleIds = new List<string>();
                foreach (IRule rule in allRules)
                {
                    ruleIds.Add(rule.Code);
                }

                // Serialize rule identifiers to JSON
                string json = JsonSerializer.Serialize(ruleIds, new JsonSerializerOptions { WriteIndented = true });

                // Save JSON to file
                string outputPath = "rules.json";
                File.WriteAllText(outputPath, json);

                Console.WriteLine($"Successfully enumerated {ruleIds.Count} rule identifiers and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}