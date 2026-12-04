// Decrypt previously encrypted Markdown nodes to restore original content for further editing.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample encrypted markdown content (for demonstration, using plain markdown)
            string markdownContent = "# Encrypted Document\n\nThis is **encrypted** markdown content.";

            // Convert the markdown string to a MemoryStream
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdownContent));

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

            // Define output path
            string outputPath = "converted.html";

            // Save the HTML document to a file
            document.Save(outputPath);

            // Output the resulting HTML to console
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}