// Export Code and Description for documented HTML accessibility guideline 1.2 through WebAccessibility.Rules to a local JSON report.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html.Accessibility;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility
            WebAccessibility webAccessibility = new WebAccessibility();

            // Get the principle that contains guideline 1.2 (principle "1")
            Principle principle = webAccessibility.Rules.GetPrinciple("1");
            if (principle == null)
            {
                Console.WriteLine("Principle '1' not found.");
                return;
            }

            // Get guideline 1.2
            Guideline guideline = principle.GetGuideline("1.2");
            if (guideline == null)
            {
                Console.WriteLine("Guideline '1.2' not found.");
                return;
            }

            // Prepare JSON report with Code and Description
            var report = new Dictionary<string, string>
            {
                { "Code", guideline.Code },
                { "Description", guideline.Description }
            };

            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

            // Save report to a local file
            string outputPath = "guideline_report.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}