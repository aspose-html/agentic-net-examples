// Assign missing ids to h1-h3 headings using QuerySelectorAll and export id list to heading_ids.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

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
                // Load the HTML document
                HTMLDocument document = new HTMLDocument(htmlPath);

                // Select all h1, h2, h3 elements
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3");

                List<string> headingIds = new List<string>();

                for (int i = 0; i < headings.Length; i++)
                {
                    HTMLElement element = (HTMLElement)headings[i];
                    string id = element.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        // Generate a unique id based on tag name and index
                        string tag = element.TagName.ToLower();
                        id = $"{tag}_{i}";
                        element.SetAttribute("id", id);
                    }
                    headingIds.Add(id);
                }

                // Save the modified HTML document
                string outputHtmlPath = Path.Combine(outputFolder, Path.GetFileName(htmlPath));
                document.Save(outputHtmlPath);

                // Export the list of ids to a text file
                string idsPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + "_ids.txt");
                File.WriteAllLines(idsPath, headingIds);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}