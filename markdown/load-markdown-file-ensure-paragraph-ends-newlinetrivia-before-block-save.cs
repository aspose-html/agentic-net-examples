// Load a markdown file, ensure each paragraph ends with NewLineTrivia before the next block, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Title\n\nThis is a paragraph.\n\nAnother paragraph.");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Ensure each paragraph ends with a newline text node
            Aspose.Html.Collections.NodeList paragraphs = doc.QuerySelectorAll("p");
            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.HTMLElement p = paragraphs[i] as Aspose.Html.HTMLElement;
                if (p != null)
                {
                    Aspose.Html.Dom.Text newline = doc.CreateTextNode("\n");
                    Aspose.Html.Dom.Node parent = p.ParentNode;
                    Aspose.Html.Dom.Node next = p.NextSibling;
                    if (next != null)
                    {
                        parent.InsertBefore(newline, next);
                    }
                    else
                    {
                        parent.AppendChild(newline);
                    }
                }
            }

            // Save the modified HTML to a temporary file
            string tempHtmlPath = Path.GetTempFileName() + ".html";
            doc.Save(tempHtmlPath);

            // Convert the HTML back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(tempHtmlPath, mdOptions, outputPath);

            // Clean up temporary HTML file
            File.Delete(tempHtmlPath);

            Console.WriteLine("Conversion completed. Modified markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}