// Create a markdown document containing a heading, a paragraph with bold text, a paragraph with italic text, and save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Markdown content with heading, bold and italic paragraphs
            string markdown = "# Sample Heading\n\n**Bold text paragraph**\n\n*Italic text paragraph*";

            // Save markdown to a file
            string markdownPath = "sample.md";
            File.WriteAllText(markdownPath, markdown, Encoding.UTF8);

            // Convert markdown to HTML using Aspose.HTML
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (var stream = new MemoryStream(markdownBytes))
            {
                var htmlDocument = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");
                string htmlPath = "sample.html";
                htmlDocument.Save(htmlPath);
                Console.WriteLine("Markdown saved to: " + markdownPath);
                Console.WriteLine("Converted HTML saved to: " + htmlPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}