// Convert HTML to Markdown and include tables by enabling the Table flag in MarkdownSaveOptions.Features.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Sample</h1><table><tr><th>Name</th><th>Age</th></tr><tr><td>Alice</td><td>30</td></tr></table></body></html>";
            string outputPath = "output.md";

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link |
                               Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph |
                               Aspose.Html.Saving.MarkdownFeatures.Table;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);
            Console.WriteLine("Conversion completed. Markdown saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}