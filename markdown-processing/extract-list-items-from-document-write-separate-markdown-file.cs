// Extract all list items from the document and write them to a separate Markdown file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Input markdown file path
            string sourcePath = "input.md";
            // Output markdown file path for extracted list items
            string outputPath = "list_items.md";

            // Ensure the input file exists; create a minimal sample if not
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, @"# Sample Document

- First item
- Second item
- Third item

Some other text.

1. Ordered item one
2. Ordered item two
");
            }

            // Convert Markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Get all <li> elements
            HTMLCollection listItems = document.GetElementsByTagName("li");

            var lines = new List<string>();
            for (int i = 0; i < listItems.Length; i++)
            {
                Node node = listItems[i];
                // Extract the text content of the list item
                string text = node.TextContent?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(text))
                {
                    // Write as a markdown bullet
                    lines.Add("- " + text);
                }
            }

            // Write extracted items to the output markdown file
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Extracted {lines.Count} list items to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}