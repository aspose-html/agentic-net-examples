// For supplied local HTML, instantiate WebAccessibility, retrieve descriptions for rules "H2" and "H37", and save to RuleDescriptions_H2_H37.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h2>Header</h2><p>Content</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            var ruleCodes = new string[] { "H2", "H37" };
            var rules = webAccessibility.Rules.GetRules(ruleCodes);

            var lines = new List<string>();
            foreach (var rule in rules)
            {
                lines.Add($"{rule.Code}: {rule.Description}");
            }

            string outputPath = "RuleDescriptions_H2_H37.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Rule descriptions saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}