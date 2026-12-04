// Create a MarkdownSaveOptions object with the Git preset and additional feature flags, then convert HTML.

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
            // Define input HTML file path
            string htmlPath = "sample.html";
            // Create a minimal HTML file
            File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, world!</p></body></html>");

            // Define output Markdown file path
            string outputPath = "output.md";

            // Create MarkdownSaveOptions with Git preset
            MarkdownSaveOptions options = MarkdownSaveOptions.Git;
            // Add additional feature flags
            options.Features = MarkdownFeatures.Link | MarkdownFeatures.AutomaticParagraph;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Markdown saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}