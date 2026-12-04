// Load a markdown file, replace the second heading's text with "Modified Section" after clearing children, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Title\n\n## First Section\n\nSome content.\n\n## Second Section\n\nMore content.";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Load markdown file into a stream
            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Convert markdown to HTMLDocument
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Select all heading elements (h1‑h6)
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                if (headings != null && headings.Length > 1)
                {
                    // Get the second heading
                    HTMLElement secondHeading = headings[1] as HTMLElement;
                    if (secondHeading != null)
                    {
                        // Clear existing children
                        while (secondHeading.HasChildNodes())
                        {
                            Node child = secondHeading.FirstChild;
                            secondHeading.RemoveChild(child);
                        }

                        // Append new text node
                        Text newText = document.CreateTextNode("Modified Section");
                        secondHeading.AppendChild(newText);
                    }
                }

                // Save the modified HTML document
                document.Save(outputPath);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}