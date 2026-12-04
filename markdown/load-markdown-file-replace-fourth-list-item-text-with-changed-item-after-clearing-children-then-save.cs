// Load a markdown file, replace the fourth list item's text with "Changed item" after clearing children, then save.

using System;
using System.IO;
using System.Text;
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
            // Define input and output paths
            string inputPath = "input.md";
            string outputPath = "output.html";

            // Create a sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = @"# Sample List
- Item 1
- Item 2
- Item 3
- Item 4
- Item 5";
                File.WriteAllText(inputPath, sampleMarkdown, Encoding.UTF8);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find all list items
            Aspose.Html.Collections.NodeList liNodes = document.QuerySelectorAll("li");
            if (liNodes != null && liNodes.Length >= 4)
            {
                // Get the fourth list item (zero‑based index)
                Aspose.Html.Dom.Element fourthItem = liNodes[3] as Aspose.Html.Dom.Element;
                if (fourthItem != null)
                {
                    // Clear existing children (if any) and set new text
                    fourthItem.TextContent = "Changed item";
                }
            }

            // Save the modified document
            document.Save(outputPath);

            // Output the resulting HTML to console
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}