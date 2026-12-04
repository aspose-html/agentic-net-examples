// Convert HTML to Markdown, enable Code and Blockquote flags, and save the result with custom MarkdownSaveOptions.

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
            string htmlPath = "input.html";
            string savePath = "output.md";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><pre><code>Console.WriteLine(\"Hello\");</code></pre><blockquote>Quote</blockquote></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Configure Markdown save options with Code and Blockquote features
            MarkdownSaveOptions options = new MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.CodeBlock | Aspose.Html.Saving.MarkdownFeatures.Blockquote;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            Console.WriteLine("Conversion completed. Markdown saved at " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}