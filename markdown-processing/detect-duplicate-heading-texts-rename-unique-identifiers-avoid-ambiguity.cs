// Detect duplicate heading texts and rename them with unique identifiers to avoid ambiguity.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputHtml";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                // Load the HTML document from file
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                // Select all heading elements
                var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                // Dictionary to track occurrences of each heading text
                Dictionary<string, int> headingCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                    string originalText = element.InnerHTML?.Trim() ?? string.Empty;

                    if (headingCounts.ContainsKey(originalText))
                    {
                        headingCounts[originalText] += 1;
                        string newText = $"{originalText} ({headingCounts[originalText]})";
                        element.InnerHTML = newText;
                    }
                    else
                    {
                        headingCounts[originalText] = 0; // first occurrence, keep original
                    }
                }

                // Save the modified document to the output folder
                string fileName = Path.GetFileName(htmlPath);
                string outputPath = Path.Combine(outputFolder, fileName);
                document.Save(outputPath);
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}