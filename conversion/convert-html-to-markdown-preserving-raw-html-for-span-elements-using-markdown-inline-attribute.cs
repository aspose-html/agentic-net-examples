// Convert HTML to Markdown while preserving raw HTML for span elements using the markdown='inline' attribute.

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
            // Prepare sample HTML content with a span that has markdown='inline' attribute
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body><p>Hello <span markdown='inline'>**world**</span>!</p></body></html>";
            string htmlPath = "sample.html";
            File.WriteAllText(htmlPath, htmlContent);

            // Define output Markdown file path
            string markdownPath = "output.md";

            // Create Markdown save options (default settings)
            MarkdownSaveOptions options = new MarkdownSaveOptions();

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            // Read and display the resulting Markdown
            string markdownResult = File.ReadAllText(markdownPath);
            Console.WriteLine("Converted Markdown:");
            Console.WriteLine(markdownResult);
            Console.WriteLine("Conversion completed. Markdown saved at " + Path.GetFullPath(markdownPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}