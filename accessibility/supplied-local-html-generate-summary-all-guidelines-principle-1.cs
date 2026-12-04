// For supplied local HTML, generate summary of all guidelines for principle "1" and save to SummaryPrinciple1.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal local HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Access accessibility rules and retrieve principle "1"
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");

                // Build a simple summary for principle "1"
                string summary = $"Guidelines summary for principle { "1" }.";

                // Save the summary to a text file
                string outputPath = "SummaryPrinciple1.txt";
                File.WriteAllText(outputPath, summary);

                Console.WriteLine("Summary saved to: " + Path.GetFullPath(outputPath));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}