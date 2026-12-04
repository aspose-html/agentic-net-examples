// Convert HTML to Markdown and include both ordered and unordered lists by enabling List and List flags.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing ordered and unordered lists
            string htmlContent = "<html><body><h1>Sample Document</h1><ul><li>Unordered Item 1</li><li>Unordered Item 2</li></ul><ol><li>Ordered Item 1</li><li>Ordered Item 2</li></ol></body></html>";

            // Create an HTMLDocument from the inline HTML
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure Markdown save options to include list handling
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.List |
                               Aspose.Html.Saving.MarkdownFeatures.Link |
                               Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Define output Markdown file path
            string outputPath = "output.md";

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"HTML successfully converted to Markdown at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}