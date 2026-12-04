// Export Code and Description for documented HTML accessibility principle 1 through WebAccessibility.Rules to a local JSON report.

using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using Aspose.Html.Accessibility;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve the first documented principle (principle 1)
            IEnumerable<Aspose.Html.Accessibility.Principle> principles = webAccessibility.Rules.GetPrinciples();
            Aspose.Html.Accessibility.Principle principle = System.Linq.Enumerable.FirstOrDefault(principles);

            if (principle == null)
            {
                Console.WriteLine("No accessibility principles were found.");
                return;
            }

            // Prepare report data
            var reportItem = new ReportItem
            {
                Code = principle.Code,
                Description = principle.Description
            };

            // Serialize to JSON
            var jsonOptions = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
            string json = System.Text.Json.JsonSerializer.Serialize(reportItem, jsonOptions);

            // Write JSON report to a local file
            string outputPath = "accessibility_report.json";
            System.IO.File.WriteAllText(outputPath, json);

            Console.WriteLine($"Accessibility principle exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Simple DTO for JSON serialization
public class ReportItem
{
    public string Code { get; set; }
    public string Description { get; set; }
}