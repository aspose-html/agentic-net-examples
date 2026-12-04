// Use the MarkdownSaveOptions.Git preset and add custom feature flags to include blockquote conversion from HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><blockquote>Example quote</blockquote></body></html>";
            string outputPath = "output.md";

            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Blockquote;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);

            Console.WriteLine("Markdown file created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}