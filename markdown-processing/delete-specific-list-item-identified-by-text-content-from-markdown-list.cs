// Delete a specific list item identified by its text content from a Markdown list.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = @"
# Sample List

- Apple
- Banana
- Cherry
- Date
";

            // Convert markdown to HTMLDocument
            using (var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                var htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Target text to remove
                string targetText = "Cherry";

                // Find and remove matching <li> elements
                var listItems = htmlDoc.GetElementsByTagName("li");
                for (int i = listItems.Length - 1; i >= 0; i--)
                {
                    var li = listItems[i] as Aspose.Html.Dom.Element;
                    if (li != null && li.TextContent.Trim().Equals(targetText, StringComparison.OrdinalIgnoreCase))
                    {
                        var parent = li.ParentNode;
                        if (parent != null)
                        {
                            parent.RemoveChild(li);
                        }
                    }
                }

                // Save the modified document back to markdown
                string outputPath = "output.md";
                var mdOptions = new MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputPath);

                Console.WriteLine($"Modified markdown saved to: {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}