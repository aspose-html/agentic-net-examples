// For supplied local HTML, instantiate WebAccessibility, list all criterion codes for guideline "1.2", and save to Guideline1_2Criteria.txt.

using System;
using System.IO;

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
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Get the principle (e.g., "1")
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");

            // Get the guideline "1.2"
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.2");

            // Attempt to retrieve a specific criterion (e.g., "1.2.1")
            Aspose.Html.Accessibility.Criterion criterion = guideline.GetCriterion("1.2.1");

            // Prepare output file
            string outputPath = "Guideline1_2Criterion.txt";
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (criterion != null)
                {
                    writer.WriteLine($"Code: {criterion.Code}");
                    writer.WriteLine($"Description: {criterion.Description}");
                    writer.WriteLine($"Level: {criterion.Level}");
                }
                else
                {
                    writer.WriteLine("Criterion with code '1.2.1' not found.");
                }
            }

            Console.WriteLine($"Criterion information has been saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}