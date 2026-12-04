// Use MarkdownSyntaxFactory to create an Emphasis node for bold text and append to a paragraph, then save.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a simple markdown string
            string markdown = "# Sample Title\n**Bold Text**";

            // Convert the markdown to an HTML document
            using var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown));
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

            // Save the resulting HTML document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}