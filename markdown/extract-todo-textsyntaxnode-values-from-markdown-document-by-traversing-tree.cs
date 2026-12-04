// For a supplied Markdown document, extract all TextSyntaxNode values containing the word TODO by traversing the tree and write them to todos.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Document\n\n- TODO: Fix the login bug\n- Completed task\n\nAdditional notes with TODO inside.\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare output file
            string outputPath = "todos.txt";
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            // Traverse text nodes and collect TODO entries
            var iterator = document.CreateNodeIterator(document.Body, Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT, null);
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                if (node.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                {
                    var textNode = (Aspose.Html.Dom.Text)node;
                    string text = textNode.Data;
                    if (text != null && text.Contains("TODO"))
                    {
                        File.AppendAllLines(outputPath, new[] { text.Trim() });
                    }
                }
            }

            Console.WriteLine($"Extraction completed. TODO items written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}