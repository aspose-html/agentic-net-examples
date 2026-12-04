// Enumerate the documented HTML WCAG criteria and their technique codes through WebAccessibility.Rules and save a local report.

using System;
using System.IO;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Initialize accessibility components
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var validationResult = validator.Validate(document);

            // Prepare report file
            string reportPath = "AccessibilityReport.txt";
            using (var writer = new StreamWriter(reportPath))
            {
                writer.WriteLine("WCAG Principles, Guidelines, Criteria, Rules and Technique Codes");
                writer.WriteLine("------------------------------------------------------------");

                // Enumerate through the rules hierarchy using reflection (API details may vary)
                foreach (var principle in webAccessibility.Rules.GetPrinciples())
                {
                    WriteProperty(writer, principle, "Code", "Principle");
                    WriteProperty(writer, principle, "Description", null, indent: 1);

                    var guidelines = GetEnumerableProperty(principle, "Guidelines");
                    if (guidelines != null)
                    {
                        foreach (var guideline in guidelines)
                        {
                            WriteProperty(writer, guideline, "Code", "Guideline", indent: 2);
                            WriteProperty(writer, guideline, "Description", null, indent: 3);

                            var criteria = GetEnumerableProperty(guideline, "Criteria");
                            if (criteria != null)
                            {
                                foreach (var criterion in criteria)
                                {
                                    WriteProperty(writer, criterion, "Code", "Criterion", indent: 4);
                                    WriteProperty(writer, criterion, "Description", null, indent: 5);

                                    var rules = GetEnumerableProperty(criterion, "Rules");
                                    if (rules != null)
                                    {
                                        foreach (var rule in rules)
                                        {
                                            WriteProperty(writer, rule, "Code", "Rule", indent: 6);
                                            WriteProperty(writer, rule, "Description", null, indent: 7);

                                            var techniques = GetEnumerableProperty(rule, "Techniques");
                                            if (techniques != null)
                                            {
                                                foreach (var technique in techniques)
                                                {
                                                    WriteProperty(writer, technique, "Code", "Technique", indent: 8);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                writer.WriteLine();
                writer.WriteLine($"Validation Success: {validationResult.Success}");
                writer.WriteLine("Validation Details:");
                foreach (var ruleResult in validationResult.Details)
                {
                    writer.WriteLine($"- Rule: {ruleResult.Rule.Code} ({(ruleResult.Success ? "Pass" : "Fail")})");
                    foreach (var error in ruleResult.Errors)
                    {
                        writer.WriteLine($"  * Error: {error.Error.ErrorMessage}");
                    }
                }
            }

            Console.WriteLine($"Accessibility report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper to write a property value with optional label and indentation
    private static void WriteProperty(StreamWriter writer, object obj, string propertyName, string label, int indent = 0)
    {
        var prop = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (prop != null)
        {
            var value = prop.GetValue(obj);
            string prefix = new string(' ', indent * 2);
            if (!string.IsNullOrEmpty(label))
                writer.WriteLine($"{prefix}{label}: {value}");
            else
                writer.WriteLine($"{prefix}{value}");
        }
    }

    // Helper to get an IEnumerable property via reflection
    private static IEnumerable GetEnumerableProperty(object obj, string propertyName)
    {
        var prop = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (prop != null)
        {
            var value = prop.GetValue(obj) as IEnumerable;
            return value;
        }
        return null;
    }
}