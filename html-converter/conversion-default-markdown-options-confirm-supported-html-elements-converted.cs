// Perform conversion with default MarkdownSaveOptions and confirm that all supported HTML elements are converted.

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

            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                "<h1>Heading 1</h1>" +
                "<h2>Heading 2</h2>" +
                "<p>This is a <strong>bold</strong> and <em>italic</em> paragraph.</p>" +
                "<ul><li>Item 1</li><li>Item 2</li></ul>" +
                "<ol><li>First</li><li>Second</li></ol>" +
                "<a href=\"https://example.com\">Link</a>" +
                "<img src=\"https://example.com/image.png\" alt=\"Example Image\"/>" +
                "<blockquote>Quote</blockquote>" +
                "<code>inline code</code>" +
                "<pre><code>block code</code></pre>" +
                "<table><thead><tr><th>Header1</th><th>Header2</th></tr></thead>" +
                "<tbody><tr><td>Cell1</td><td>Cell2</td></tr></tbody></table>" +
                "</body></html>";

            File.WriteAllText(htmlPath, htmlContent);

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            string markdown = File.ReadAllText(markdownPath);
            Console.WriteLine("Conversion succeeded. Markdown output:");
            Console.WriteLine(markdown);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}