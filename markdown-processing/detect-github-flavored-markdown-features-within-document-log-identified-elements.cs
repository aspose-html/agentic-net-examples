// Detect GitHub Flavored Markdown features within a document and log identified elements.

using System;
using System.Text;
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
            // Sample GitHub Flavored Markdown content
            string markdown = "# Sample Document\n\n" +
                              "- [ ] Task item 1\n" +
                              "- [x] Task item 2\n\n" +
                              "| Header1 | Header2 |\n" +
                              "|---------|---------|\n" +
                              "| Cell1   | Cell2   |\n\n" +
                              "~~Strikethrough text~~\n";

            // Convert Markdown to HTMLDocument
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Detect tables (GFM feature)
                Aspose.Html.Collections.NodeList tables = document.QuerySelectorAll("table");
                foreach (Node node in tables)
                {
                    Element element = node as Element;
                    if (element != null)
                    {
                        Console.WriteLine("Detected Table:");
                        Console.WriteLine(element.OuterHTML);
                    }
                }

                // Detect task list checkboxes (GFM feature)
                Aspose.Html.Collections.NodeList checkboxes = document.QuerySelectorAll("input[type=checkbox]");
                foreach (Node node in checkboxes)
                {
                    Element element = node as Element;
                    if (element != null)
                    {
                        Console.WriteLine("Detected Task List Checkbox:");
                        Console.WriteLine(element.OuterHTML);
                    }
                }

                // Detect strikethrough (GFM feature)
                Aspose.Html.Collections.NodeList strikes = document.QuerySelectorAll("del");
                foreach (Node node in strikes)
                {
                    Element element = node as Element;
                    if (element != null)
                    {
                        Console.WriteLine("Detected Strikethrough:");
                        Console.WriteLine(element.OuterHTML);
                    }
                }

                // Optionally, output the full converted HTML
                Console.WriteLine("Full HTML output:");
                Console.WriteLine(document.DocumentElement.OuterHTML);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}