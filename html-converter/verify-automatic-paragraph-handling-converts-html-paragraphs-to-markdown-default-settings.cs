// Verify that automatic paragraph handling correctly converts HTML paragraphs to Markdown using default settings.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output Markdown file paths
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            // Create a minimal HTML file with paragraphs
            string htmlContent = "<html><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Configure Markdown save options with automatic paragraph handling
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            // Read and display the resulting Markdown
            string markdown = System.IO.File.ReadAllText(markdownPath);
            System.Console.WriteLine("Converted Markdown:");
            System.Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}