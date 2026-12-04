// Convert supplied local HTML to Markdown with MarkdownSaveOptions.Formatter set to the native Git formatting style.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><p>This is a sample HTML file.</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Use the Git preset for Markdown conversion
            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown saved to: {markdownPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}