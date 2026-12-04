// Convert an HTML document to Markdown while preserving inline HTML blocks marked with markdown='inline'.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "output.md";

            // Create a minimal HTML file with an inline HTML block
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body>" +
                                 "<p>Hello, world!</p>" +
                                 "<div markdown='inline'><span>Some <b>HTML</b> inside inline block.</span></div>" +
                                 "</body></html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Configure Markdown conversion options
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, savePath);

            // Output the resulting Markdown
            string markdown = File.ReadAllText(savePath);
            Console.WriteLine("Conversion completed. Markdown content:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}