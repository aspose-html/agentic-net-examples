// Convert HTML to Markdown, preserve inline HTML for div elements, and disable image conversion via Features.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output Markdown file paths
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            // Create a minimal HTML file with a div containing inline HTML and an image
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div><span>Inline <b>HTML</b> inside div.</span></div>
    <p>Image below should be ignored in Markdown conversion.</p>
    <img src=""https://example.com/image.png"" alt=""Sample Image"" />
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure Markdown conversion options
            var options = new MarkdownSaveOptions();
            // Preserve links and automatic paragraphs; additional feature flags can be combined as needed
            options.Features = MarkdownFeatures.Link | MarkdownFeatures.AutomaticParagraph;

            // Perform the conversion from HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine($"Conversion completed. Markdown saved to: {markdownPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}