// Validate that the document does not contain any raw HTML tags to ensure strict Markdown compliance.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdownContent = "# Sample Document\nThis is a paragraph without raw HTML.\n";

            // Convert markdown to HTMLDocument (demonstration of Aspose.HTML usage)
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdownContent);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // ConvertMarkdown returns an HTMLDocument
                var htmlDocument = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");
                // The htmlDocument can be used further if needed
                // For this example we only validate the original markdown source
            }

            // Validate that the markdown does not contain raw HTML tags
            Regex htmlTagRegex = new Regex(@"<\s*\/?\s*[a-zA-Z][^>]*>", RegexOptions.Compiled);
            bool containsRawHtml = htmlTagRegex.IsMatch(markdownContent);

            if (containsRawHtml)
            {
                Console.WriteLine("The document contains raw HTML tags.");
            }
            else
            {
                Console.WriteLine("The document does NOT contain raw HTML tags.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}