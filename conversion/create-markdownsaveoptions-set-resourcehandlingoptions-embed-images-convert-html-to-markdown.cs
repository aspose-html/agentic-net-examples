// Create MarkdownSaveOptions, set ResourceHandlingOptions to embed images, and convert HTML to Markdown.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path
            string sourcePath = "sample.html";
            // Create a minimal HTML file with an image reference
            string htmlContent = "<!DOCTYPE html><html><body><h1>Sample</h1><img src=\"https://example.com/image.png\" alt=\"Example Image\" /></body></html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Define output Markdown file path
            string savePath = "output.md";

            // Create Markdown save options and embed all resources (including images)
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Embed;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, savePath);

            Console.WriteLine("Conversion completed. Markdown saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}