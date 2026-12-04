// Export Code and Description for documented HTML accessibility criterion 1.2.1 through WebAccessibility.Rules to a local JSON report.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html.Accessibility;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Initialize WebAccessibility
            WebAccessibility webAccessibility = new WebAccessibility();

            // Navigate to the specific criterion 1.2.1
            Principle principle = webAccessibility.Rules.GetPrinciple("1");
            Guideline guideline = principle.GetGuideline("2");
            Criterion criterion = guideline.GetCriterion("1.2.1");

            if (criterion == null)
            {
                Console.WriteLine("Criterion 1.2.1 not found.");
                return;
            }

            // Build report data
            var report = new Dictionary<string, object>
            {
                ["Code"] = criterion.Code,
                ["Description"] = criterion.Description,
                ["Level"] = criterion.Level
            };

            var techniques = new List<Dictionary<string, string>>();
            foreach (IRule technique in criterion.SufficientTechniques)
            {
                var techInfo = new Dictionary<string, string>
                {
                    ["Code"] = technique.Code,
                    ["Description"] = technique.Description
                };
                techniques.Add(techInfo);
            }
            report["SufficientTechniques"] = techniques;

            // Serialize to JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON report to file
            string outputPath = "criterion_1_2_1_report.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}