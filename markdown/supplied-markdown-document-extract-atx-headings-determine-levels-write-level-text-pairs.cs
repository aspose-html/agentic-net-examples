// For a supplied Markdown document, extract all ATX headings, determine levels via GetOpeningTag, and write level-text pairs to headings_levels.csv.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "Input";
            string outputFolder = "Output";

            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);
            if (!System.IO.Directory.Exists(inputFolder))
                System.IO.Directory.CreateDirectory(inputFolder);

            // Create a sample markdown file
            string samplePath = System.IO.Path.Combine(inputFolder, "sample.md");
            string markdownContent = "# Title\n## Section 1\n### Subsection A\n## Section 2\n### Subsection B\n#### Deep Heading";
            System.IO.File.WriteAllText(samplePath, markdownContent);

            foreach (string mdPath in System.IO.Directory.GetFiles(inputFolder, "*.md"))
            {
                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath);

                // Select all ATX headings (h1-h6)
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                // Prepare CSV output
                string csvPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(mdPath) + ".csv");
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(csvPath, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("Level,Text");
                    for (int i = 0; i < headings.Length; i++)
                    {
                        Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                        string tag = element.TagName.ToLower();
                        int level = int.Parse(tag.Substring(1));
                        string text = element.TextContent.Trim().Replace("\"", "\"\"");
                        writer.WriteLine($"{level},\"{text}\"");
                    }
                }
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}