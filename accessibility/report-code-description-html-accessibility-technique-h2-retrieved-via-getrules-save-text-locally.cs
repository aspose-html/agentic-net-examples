// Report Code and Description for HTML accessibility technique H2 retrieved through WebAccessibility.Rules.GetRules and save the text locally.

using System;
using System.IO;
using Aspose.Html.Accessibility;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve rules for technique H2
            var techniqueCodes = new string[] { "H2" };
            var rules = webAccessibility.Rules.GetRules(techniqueCodes);

            // Define output file path
            var outputPath = "H2_rules.txt";

            // Write code and description of each rule to the file
            using (var writer = new System.IO.StreamWriter(outputPath, false))
            {
                foreach (var rule in rules)
                {
                    writer.WriteLine($"Code: {rule.Code}");
                    writer.WriteLine($"Description: {rule.Description}");
                    writer.WriteLine();
                }
            }

            Console.WriteLine($"Accessibility technique H2 rules saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}