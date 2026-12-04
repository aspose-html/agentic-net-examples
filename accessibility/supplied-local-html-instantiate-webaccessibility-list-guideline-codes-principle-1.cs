// For supplied local HTML, instantiate WebAccessibility, list all guideline codes for principle "1", and save to Principle1Guidelines.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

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
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>");
            }

            // Load the HTML document (required for validation context)
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility and get principle "1"
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");

            // Enumerate all guidelines of the principle
            // Assuming the API provides GetGuidelines() returning IEnumerable<Guideline>
            IEnumerable<Aspose.Html.Accessibility.Guideline> guidelines = principle.GetGuidelines();

            var lines = new List<string>();
            foreach (var guideline in guidelines)
            {
                lines.Add(guideline.Code);
            }

            // Save the guideline codes to a text file
            File.WriteAllLines("Principle1Guidelines.txt", lines);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}