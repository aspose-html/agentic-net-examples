// Create a MarkdownSaveOptions instance that disables image conversion and convert the HTML to Markdown.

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
            // Define input HTML file path and create a minimal HTML file
            string sourcePath = "sample.html";
            string htmlContent = "<html><body><h1>Hello</h1><p>This is a sample.</p></body></html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Define output Markdown file path
            string savePath = "output.md";

            // Create MarkdownSaveOptions (image conversion disabling not available in this API version)
            var options = new Aspose.Html.Saving.MarkdownSaveOptions();
            // options.ConvertImages = false; // Property not present in the current API

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, savePath);

            Console.WriteLine("Markdown saved to " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}