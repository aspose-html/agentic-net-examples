// Use MarkdownSaveOptions to enable only heading conversion while leaving other elements unchanged.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<h1>Sample Title</h1><p>This is a paragraph.</p><a href='https://example.com'>Example Link</a>";
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.md");

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            // Disable all optional features; headings are converted by default
            options.Features = (Aspose.Html.Saving.MarkdownFeatures)0;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}