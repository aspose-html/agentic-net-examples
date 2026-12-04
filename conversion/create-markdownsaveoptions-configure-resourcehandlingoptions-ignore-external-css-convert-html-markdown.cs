// Create MarkdownSaveOptions, configure ResourceHandlingOptions to ignore external CSS, and convert HTML to Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"><style>body{color:red;}</style></head><body><h1>Hello World</h1><p>This is a sample.</p></body></html>";
            string outputPath = "output.md";

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;
            options.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Ignore;
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Save;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}