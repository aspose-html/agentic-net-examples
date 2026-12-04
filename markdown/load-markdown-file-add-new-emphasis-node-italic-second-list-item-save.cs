// Load a markdown file, add a new Emphasis node for italic inside the second list item and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string markdownPath = "sample.md";
            if (!File.Exists(markdownPath))
            {
                string sampleContent = "# Sample\n- Item 1\n- Item 2\n- Item 3\n";
                File.WriteAllText(markdownPath, sampleContent, Encoding.UTF8);
            }

            // Load markdown into a stream
            string markdownText = File.ReadAllText(markdownPath, Encoding.UTF8);
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdownText)))
            {
                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Find the second list item (<li>)
                Aspose.Html.Collections.NodeList liNodes = document.QuerySelectorAll("li");
                if (liNodes.Length < 2)
                {
                    Console.WriteLine("The markdown does not contain at least two list items.");
                    return;
                }

                Node secondLiNode = liNodes[1];
                Aspose.Html.HTMLElement secondLi = secondLiNode as Aspose.Html.HTMLElement;
                if (secondLi == null)
                {
                    Console.WriteLine("Failed to cast the second <li> element.");
                    return;
                }

                // Create an <em> element with italic text
                Aspose.Html.HTMLElement em = document.CreateElement("em") as Aspose.Html.HTMLElement;
                em.TextContent = "italic text";

                // Append the <em> element to the second list item
                secondLi.AppendChild(em);

                // Save the modified document back to markdown
                string outputPath = "output.md";
                MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);

                Console.WriteLine("Conversion completed. Modified markdown saved at " + outputPath);
                Console.WriteLine("Resulting Markdown content:");
                Console.WriteLine(File.ReadAllText(outputPath, Encoding.UTF8));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}