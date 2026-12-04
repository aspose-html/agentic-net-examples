// For supplied local HTML, instantiate WebAccessibility, retrieve guideline "1.2" Description, and save to Guideline1_2Title.txt.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve principle and guideline
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.2");

            // Get description and save to file
            string description = guideline.Description ?? string.Empty;
            string outputPath = "Guideline1_2Title.txt";
            File.WriteAllText(outputPath, description);

            Console.WriteLine("Guideline description saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}