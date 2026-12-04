// Load notes.html using HTMLDocument, convert to Markdown using documented workflow, and save notes_converted.md.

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
            string htmlPath = "notes.html";
            string markdownPath = "notes_converted.md";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Notes</title></head><body><h1>Sample Notes</h1><p>This is a sample note.</p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Set up Markdown save options
            MarkdownSaveOptions options = new MarkdownSaveOptions();

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + markdownPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}