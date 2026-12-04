// For a supplied Markdown document, reconstruct each heading"s full text by concatenating TextSyntaxNode and WhitespaceSyntaxNode children, then save to headings_text.txt.

using System;
using System.Collections.Generic;
using System.IO;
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
            // Sample markdown content
            string markdownContent = "# Heading One\n\n## Heading Two\n\nSome paragraph text.\n\n### Heading Three";

            // Create a temporary markdown file
            string markdownPath = "sample.md";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Select all heading elements (h1-h6)
            Aspose.Html.Collections.NodeList headingNodes = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            List<string> headings = new List<string>();
            for (int i = 0; i < headingNodes.Length; i++)
            {
                HTMLElement heading = headingNodes[i] as HTMLElement;
                if (heading != null)
                {
                    headings.Add(heading.TextContent);
                }
            }

            // Save headings to a text file
            string outputPath = "headings_text.txt";
            File.WriteAllLines(outputPath, headings);

            Console.WriteLine("Headings extracted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}