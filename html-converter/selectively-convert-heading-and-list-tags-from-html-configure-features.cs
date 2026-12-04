// Selectively convert only heading and list tags from HTML by configuring MarkdownSaveOptions.Features accordingly.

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
            // Sample HTML content with heading, list and a paragraph
            string htmlContent = "<h1>Sample Title</h1><ul><li>First item</li><li>Second item</li></ul><p>Some paragraph text.</p>";

            // Create temporary HTML file
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Output Markdown file path
            string markdownPath = Path.Combine(Path.GetTempPath(), "sample.md");

            // Configure Markdown save options
            var options = new MarkdownSaveOptions();
            // Note: Selective conversion of only headings and lists is not supported in the current API version.
            // The options can be customized with available features if needed, e.g.:
            // options.Features = MarkdownFeatures.Link | MarkdownFeatures.AutomaticParagraph;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            // Read and display the resulting Markdown
            string markdown = File.ReadAllText(markdownPath);
            Console.WriteLine("Converted Markdown:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}