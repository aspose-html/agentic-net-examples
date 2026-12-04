// Convert HTML to Markdown and enable both List and Table flags in MarkdownSaveOptions.Features for comprehensive conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Sample</h1><ul><li>Item 1</li><li>Item 2</li></ul><table><tr><th>Header</th></tr><tr><td>Cell</td></tr></table></body></html>";
            string markdownPath = "output.md";

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.List | Aspose.Html.Saving.MarkdownFeatures.Table;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, markdownPath);

            Console.WriteLine("Conversion completed. Markdown saved to: " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}