// Apply a GitLab Flavored Markdown template through MarkdownSaveOptions.Template before performing the conversion.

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
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1><p>This is a sample HTML file.</p></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Configure Markdown save options using the Git preset
            Aspose.Html.Saving.MarkdownSaveOptions options = Aspose.Html.Saving.MarkdownSaveOptions.Git;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Markdown file created at: " + Path.GetFullPath(markdownPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}