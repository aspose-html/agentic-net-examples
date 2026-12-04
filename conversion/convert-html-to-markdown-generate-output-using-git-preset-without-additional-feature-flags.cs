// Convert HTML to Markdown and generate output using the Git preset without additional feature flags.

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
            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1><p>This is a sample HTML file.</p></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Define output Markdown file path
            string outputPath = "output.md";

            // Use the Git preset for Markdown conversion
            MarkdownSaveOptions options = MarkdownSaveOptions.Git;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}