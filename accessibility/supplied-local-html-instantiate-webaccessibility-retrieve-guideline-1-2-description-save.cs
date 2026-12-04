// For supplied local HTML, instantiate WebAccessibility, retrieve guideline "1.2" description, and save to Guideline1_2Description.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(htmlPath, sampleContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve principle (assuming code "1") and guideline "1.2"
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.2");

            // Get description
            string description = guideline.Description;

            // Save description to file
            string outputPath = "Guideline1_2Description.txt";
            File.WriteAllText(outputPath, description);

            Console.WriteLine("Guideline description saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}