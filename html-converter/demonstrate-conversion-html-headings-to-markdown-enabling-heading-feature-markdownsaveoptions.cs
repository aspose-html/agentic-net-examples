// Demonstrate conversion of HTML headings to Markdown by enabling the Heading feature in MarkdownSaveOptions.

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
            string htmlContent = "<h1>Title</h1><h2>Subtitle</h2><p>This is a paragraph.</p>";
            string outputPath = "output.md";

            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            // Enable desired features (heading conversion is performed by default)
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);

            string markdown = File.ReadAllText(outputPath);
            Console.WriteLine("Conversion completed. Markdown content:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}