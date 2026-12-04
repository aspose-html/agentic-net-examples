// Remove any embedded HTML tags from the Markdown content to ensure pure Markdown output.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown containing embedded HTML tags
            string markdownContent = "# Sample Title\n\nThis is a paragraph with <b>bold</b> HTML tag.\n\n<ul><li>Item 1</li><li>Item 2</li></ul>";

            // Convert markdown string to a stream
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdownContent);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // Convert Markdown to HTMLDocument
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Prepare Markdown save options
                MarkdownSaveOptions options = new MarkdownSaveOptions();

                // Temporary file to store the pure markdown result
                string tempPath = Path.GetTempFileName();

                // Convert HTMLDocument back to Markdown (HTML tags will be stripped)
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, tempPath);

                // Read the resulting pure markdown
                string pureMarkdown = File.ReadAllText(tempPath);

                // Clean up temporary file
                File.Delete(tempPath);

                // Output the cleaned markdown
                Console.WriteLine("Pure Markdown Output:");
                Console.WriteLine(pureMarkdown);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}