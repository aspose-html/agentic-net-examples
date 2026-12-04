// Test conversion of HTML containing script tags to ensure scripts are omitted from the resulting Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a script tag
            string htmlContent = "<!DOCTYPE html><html><head><script>console.log('test');</script></head><body><h1>Hello World</h1></body></html>";
            string baseUri = "about:blank";

            // Configure Markdown conversion options to discard JavaScript resources
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Discard;

            // Convert HTML to Markdown and save to a temporary file
            string tempPath = Path.GetTempFileName();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);

            // Read the resulting Markdown
            string markdown = File.ReadAllText(tempPath);
            File.Delete(tempPath);

            // Output the Markdown
            Console.WriteLine("Converted Markdown:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}