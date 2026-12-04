// Extract headings h1 through h3 with document.QuerySelectorAll('h1, h2, h3') and save each line to headings.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "Output";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder); // create if missing (optional)

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                // Load HTML document
                var document = new Aspose.Html.HTMLDocument(htmlPath);

                // Select all h1, h2, h3 elements
                var headings = document.QuerySelectorAll("h1, h2, h3");

                var lines = new List<string>();

                for (int i = 0; i < headings.Length; i++)
                {
                    var element = (Aspose.Html.HTMLElement)headings[i];
                    string text = element.TextContent.Trim();
                    if (!string.IsNullOrEmpty(text))
                        lines.Add(text);
                }

                // Determine output file path
                string outputPath = Path.Combine(
                    outputFolder,
                    Path.GetFileNameWithoutExtension(htmlPath) + "_headings.txt");

                // Write headings to file
                File.WriteAllLines(outputPath, lines);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}