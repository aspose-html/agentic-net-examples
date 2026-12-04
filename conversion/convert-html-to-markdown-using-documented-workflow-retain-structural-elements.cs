// Convert HTML to Markdown using the documented workflow to retain structural elements.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string markdownPath = "sample.md";

            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1><p>This is a <a href=\"https://example.com\">link</a>.</p></body></html>";

            File.WriteAllText(htmlPath, htmlContent);

            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            string markdown = File.ReadAllText(markdownPath);
            Console.WriteLine("Converted Markdown:");
            Console.WriteLine(markdown);
            Console.WriteLine("Conversion completed. Markdown saved at " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}