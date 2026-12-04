// Save the resulting Markdown content to a .md file after conversion using a user‑specified output path.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><p>This is a sample HTML.</p></body></html>";
            string baseUri = "about:blank";

            // Temporary file to hold intermediate Markdown
            string tempPath = System.IO.Path.GetTempFileName();

            // Convert HTML to Markdown
            var markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, markdownOptions, tempPath);

            // Read the generated Markdown
            string markdown = System.IO.File.ReadAllText(tempPath);
            System.IO.File.Delete(tempPath);

            // User‑specified output path for the final .md file
            string outputPath = "result.md";
            System.IO.File.WriteAllText(outputPath, markdown);

            Console.WriteLine($"Markdown saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}