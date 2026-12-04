// Generate an index Markdown file linking to each split chapter file for quick access.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define chapter file names
            string[] chapters = { "chapter1.md", "chapter2.md", "chapter3.md" };

            // Create minimal chapter files
            for (int i = 0; i < chapters.Length; i++)
            {
                string chapterContent = $"# Chapter {i + 1}\n\nThis is the content of chapter {i + 1}.";
                File.WriteAllText(chapters[i], chapterContent);
            }

            // Build HTML with links to chapters
            string htmlContent = "<ul>";
            for (int i = 0; i < chapters.Length; i++)
            {
                htmlContent += $"<li><a href=\"{chapters[i]}\">Chapter {i + 1}</a></li>";
            }
            htmlContent += "</ul>";

            // Write temporary HTML file
            string htmlPath = "index.html";
            File.WriteAllText(htmlPath, htmlContent);

            // Set up Markdown conversion options
            var markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            markdownOptions.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Convert HTML to Markdown index file
            string markdownPath = "index.md";
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, markdownOptions, markdownPath);

            Console.WriteLine("Index markdown file generated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}