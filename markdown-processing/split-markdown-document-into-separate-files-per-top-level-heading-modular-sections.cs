// Split a Markdown document into separate files for each top‑level heading to create modular sections.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "Input";
            string outputFolder = "Output";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string sourcePath = Path.Combine(inputFolder, "sample.md");
            if (!File.Exists(sourcePath))
            {
                string sampleMarkdown = "# Introduction\nThis is the introduction.\n\n# Chapter One\nContent of chapter one.\n\n# Chapter Two\nContent of chapter two.\n";
                File.WriteAllText(sourcePath, sampleMarkdown);
            }

            // Convert the markdown file to an HTML document
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Find all top‑level headings (<h1>)
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1");

            for (int i = 0; i < headings.Length; i++)
            {
                HTMLElement heading = (HTMLElement)headings[i];
                HTMLElement nextHeading = null;
                if (i + 1 < headings.Length)
                    nextHeading = (HTMLElement)headings[i + 1];

                // Create a new empty HTML document for the section
                HTMLDocument sectionDoc = new HTMLDocument("about:blank");

                // Clone the heading and append to the new document
                Node clonedHeading = heading.CloneNode(true);
                sectionDoc.Body.AppendChild(clonedHeading);

                // Append all sibling nodes until the next heading
                Node sibling = heading.NextSibling;
                while (sibling != null && sibling != nextHeading)
                {
                    Node clonedSibling = sibling.CloneNode(true);
                    sectionDoc.Body.AppendChild(clonedSibling);
                    sibling = sibling.NextSibling;
                }

                // Save the section as temporary HTML
                string tempHtmlPath = Path.Combine(outputFolder, $"section_{i + 1}.html");
                sectionDoc.Save(tempHtmlPath);

                // Convert the temporary HTML to Markdown
                MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();
                string outputMdPath = Path.Combine(outputFolder, $"section_{i + 1}.md");
                Aspose.Html.Converters.Converter.ConvertHTML(tempHtmlPath, mdOptions, outputMdPath);

                // Clean up temporary HTML file
                if (File.Exists(tempHtmlPath))
                    File.Delete(tempHtmlPath);
            }

            Console.WriteLine("Markdown sections have been split successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}