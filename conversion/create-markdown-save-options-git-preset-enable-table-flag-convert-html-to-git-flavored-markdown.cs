// Create MarkdownSaveOptions with the Git preset, enable the Table flag, and convert HTML to Git-flavored Markdown.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello</h1><table><tr><td>Cell</td></tr></table></body></html>";
            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Table;
            string outputPath = "output.md";

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);

            Console.WriteLine($"Markdown file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}