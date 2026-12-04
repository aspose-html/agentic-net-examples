// Configure MarkdownSaveOptions to disable image conversion, enable the CodeBlock flag, and convert HTML to Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            // Create a minimal HTML file
            File.WriteAllText(htmlPath,
                "<html><body>" +
                "<h1>Hello World</h1>" +
                "<pre>code block</pre>" +
                "<img src=\"image.png\"/>" +
                "</body></html>");

            // Configure Markdown save options: disable image conversion, enable CodeBlock feature
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.CodeBlock;

            // Convert HTML to Markdown
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            Console.WriteLine("HTML has been converted to Markdown successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}