// Load a markdown file, ensure each block is separated by NewLineTrivia before saving.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input markdown file path
            string markdownPath = "input.md";
            // Ensure sample markdown file exists
            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a paragraph.\n\n- List item 1\n- List item 2");
            }

            // Read markdown content
            string markdown = File.ReadAllText(markdownPath, Encoding.UTF8);

            // Normalize block separation: ensure at least two line breaks between blocks
            string normalized = markdown.Replace("\r\n", "\n");
            normalized = Regex.Replace(normalized, @"\n{1,2}", "\n\n");

            // Convert normalized markdown to HTMLDocument
            using (MemoryStream mdStream = new MemoryStream(Encoding.UTF8.GetBytes(normalized)))
            {
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");

                // Save back to markdown with desired options
                MarkdownSaveOptions options = new MarkdownSaveOptions();
                options.Features = MarkdownFeatures.Link | MarkdownFeatures.AutomaticParagraph;

                string outputPath = "output.md";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}