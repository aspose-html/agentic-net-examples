// Load a markdown file, locate a list item, append an Emphasis node for italic to it, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Document\n\n- First item\n- Second item\n";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Locate the first list item (<li>)
            Aspose.Html.HTMLElement listItem = (Aspose.Html.HTMLElement)document.QuerySelector("li");
            if (listItem != null)
            {
                // Create an <em> element with italic text
                Aspose.Html.HTMLElement em = (Aspose.Html.HTMLElement)document.CreateElement("em");
                em.TextContent = "italic text";

                // Append the <em> node to the list item
                listItem.AppendChild(em);
            }
            else
            {
                Console.WriteLine("No <li> element found in the document.");
            }

            // Save the modified HTML document
            document.Save(outputPath);

            // Output results
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}