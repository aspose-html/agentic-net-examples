// Split an HTML document into separate files at each top‑level heading for modular publishing.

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
                // Load source document
                Aspose.Html.HTMLDocument sourceDoc = new Aspose.Html.HTMLDocument(htmlPath);

                // Select all top‑level headings (h1)
                var headings = sourceDoc.QuerySelectorAll("h1");

                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                    string title = heading.TextContent.Trim();

                    // Create a safe file name from the heading text
                    string safeTitle = SanitizeFileName(title);
                    if (string.IsNullOrEmpty(safeTitle))
                        safeTitle = "Section" + i;

                    // Create a new document for this section
                    Aspose.Html.HTMLDocument sectionDoc = new Aspose.Html.HTMLDocument();
                    Aspose.Html.HTMLElement body = sectionDoc.Body;

                    // Import the heading node
                    Aspose.Html.Dom.Node importedHeading = sectionDoc.ImportNode(heading, true);
                    body.AppendChild(importedHeading);

                    // Append following sibling nodes until the next h1 or end of document
                    Aspose.Html.Dom.Node sibling = heading.NextSibling;
                    while (sibling != null &&
                           !(sibling is Aspose.Html.HTMLElement elem && elem.TagName.Equals("h1", StringComparison.OrdinalIgnoreCase)))
                    {
                        Aspose.Html.Dom.Node importedNode = sectionDoc.ImportNode(sibling, true);
                        body.AppendChild(importedNode);
                        sibling = sibling.NextSibling;
                    }

                    // Save the split section
                    string outputPath = Path.Combine(
                        outputFolder,
                        Path.GetFileNameWithoutExtension(htmlPath) + "_" + safeTitle + ".html");

                    sectionDoc.Save(outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Helper to replace invalid filename characters with underscore
    static string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }
        // Trim spaces and limit length for safety
        return name.Trim().Replace(' ', '_');
    }
}