// Load a markdown file, locate the third heading using traversal, replace its text, and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Ensure a sample markdown file exists
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Heading 1\n## Heading 2\n### Heading 3\n#### Heading 4\n";
                File.WriteAllText(inputPath, sampleMarkdown, Encoding.UTF8);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Locate all heading elements (h1-h6)
            Aspose.Html.Collections.NodeList headingList = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            // Ensure there are at least three headings
            if (headingList.Length >= 3)
            {
                // Get the third heading (zero‑based index)
                Aspose.Html.HTMLElement thirdHeading = (Aspose.Html.HTMLElement)headingList[2];

                // Replace its text
                thirdHeading.TextContent = "Updated Third Heading";
            }
            else
            {
                Console.WriteLine("The document does not contain at least three headings.");
            }

            // Save the modified document as HTML
            document.Save(outputPath);

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}