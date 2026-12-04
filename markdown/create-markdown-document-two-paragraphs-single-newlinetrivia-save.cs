// Create a markdown document with two paragraphs separated by a single NewLineTrivia, then save.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content with two paragraphs separated by a newline
            string htmlContent = "<p>First paragraph.</p>\n<p>Second paragraph.</p>";

            // Paths for temporary HTML and final Markdown files
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            // Write HTML content to a file
            File.WriteAllText(htmlPath, htmlContent);

            // Create Markdown save options
            MarkdownSaveOptions options = new MarkdownSaveOptions();

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine("Markdown document saved to: " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}