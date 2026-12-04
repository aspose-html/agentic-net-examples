// Load a markdown file, add a nested UnorderedList inside the third list item and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string markdownPath = "sample.md";
            string outputMarkdownPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "- Item 1\n- Item 2\n- Item 3\n- Item 4");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Get all list items
            Aspose.Html.Collections.HTMLCollection listItems = document.GetElementsByTagName("li");

            // Ensure there are at least three items
            if (listItems.Length >= 3)
            {
                // Get the third <li> (zero‑based index)
                Aspose.Html.HTMLElement thirdLi = (Aspose.Html.HTMLElement)listItems[2];

                // Create a nested unordered list
                Aspose.Html.HTMLElement nestedUl = (Aspose.Html.HTMLElement)document.CreateElement("ul");

                // Add nested list items
                string[] nestedTexts = { "Subitem A", "Subitem B" };
                foreach (string text in nestedTexts)
                {
                    Aspose.Html.HTMLElement nestedLi = (Aspose.Html.HTMLElement)document.CreateElement("li");
                    Aspose.Html.Dom.Text textNode = document.CreateTextNode(text);
                    nestedLi.AppendChild(textNode);
                    nestedUl.AppendChild(nestedLi);
                }

                // Append the nested list to the third list item
                thirdLi.AppendChild(nestedUl);
            }
            else
            {
                Console.WriteLine("The markdown does not contain at least three list items.");
                return;
            }

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputMarkdownPath);

            Console.WriteLine($"Modified markdown saved to '{outputMarkdownPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}