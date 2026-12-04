// For supplied local HTML, use Principle objects to list all WCAG principles and write them to a plain text file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static string LoadHtml()
    {
        return "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
    }

    static Aspose.Html.HTMLDocument CreateDocument(string htmlContent, string baseUrl)
    {
        return new Aspose.Html.HTMLDocument(htmlContent, baseUrl);
    }

    static void Main()
    {
        try
        {
            string htmlContent = LoadHtml();
            using (Aspose.Html.HTMLDocument document = CreateDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var principles = webAccessibility.Rules.GetPrinciples();
                List<string> lines = new List<string>();
                foreach (var principle in principles)
                {
                    lines.Add(principle.Code);
                }
                string outputPath = "principles.txt";
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"WCAG principles written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}