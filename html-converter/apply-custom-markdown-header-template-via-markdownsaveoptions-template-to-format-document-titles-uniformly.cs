// Apply a custom Markdown header template via MarkdownSaveOptions.Template to format document titles uniformly.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.html";
            string outputPath = "output.md";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Document Title</h1><p>This is a sample paragraph.</p></body></html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Convert HTML to Markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            // Note: MarkdownSaveOptions does not have a Template property. Custom header formatting will be applied after conversion.
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            // Read the generated Markdown
            string markdown = File.ReadAllText(outputPath);

            // Apply a custom header template (e.g., prepend a uniform prefix to the first heading)
            // This simple example replaces the first Markdown heading with a custom formatted one.
            string[] lines = markdown.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("# "))
                {
                    string originalTitle = lines[i].Substring(2).Trim();
                    lines[i] = $"## Custom Header: {originalTitle}";
                    break;
                }
            }
            string modifiedMarkdown = string.Join(Environment.NewLine, lines);

            // Save the modified Markdown back to the file
            File.WriteAllText(outputPath, modifiedMarkdown);

            Console.WriteLine("Conversion completed. Modified Markdown saved at " + outputPath);
            Console.WriteLine("---- Modified Markdown Content ----");
            Console.WriteLine(modifiedMarkdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}