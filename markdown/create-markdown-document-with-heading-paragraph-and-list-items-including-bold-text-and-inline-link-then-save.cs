// For a supplied Markdown document, create a document with heading, paragraph, and list where items include bold text and an inline link, then save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown containing heading, paragraph, and a list with bold text and links
            string markdown = "# Sample Heading\n\nThis is a sample paragraph.\n\n- **Bold Item** with a [link](https://example.com)\n- **Another Bold** item with a [second link](https://example.org)";

            // Convert markdown to HTMLDocument
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (var stream = new MemoryStream(markdownBytes))
            {
                var document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Save the resulting HTML document
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine("HTML document saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}