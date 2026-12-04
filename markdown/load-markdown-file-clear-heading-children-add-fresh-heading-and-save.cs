// Load a markdown file, clear all children of a heading before adding new Text node "Fresh Heading", and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.md";
            string outputPath = "result.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Old Heading\nSome sample text.");
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the first heading element (e.g., <h1>)
            HTMLCollection headings = document.GetElementsByTagName("h1");
            if (headings.Length > 0)
            {
                HTMLElement heading = (HTMLElement)headings[0];

                // Remove all existing child nodes
                while (heading.FirstChild != null)
                {
                    heading.RemoveChild(heading.FirstChild);
                }

                // Add new text node "Fresh Heading"
                heading.AppendChild(document.CreateTextNode("Fresh Heading"));
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}