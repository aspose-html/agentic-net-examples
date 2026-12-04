// Convert all heading texts to title case while keeping their existing hash level markers.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content with headings
            string markdown = @"
# this is a sample heading
## another heading level two
### third level heading
Normal paragraph text.
";

            // Convert markdown to HTMLDocument
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (var markdownStream = new MemoryStream(markdownBytes))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Process heading elements (h1 to h6)
                for (int level = 1; level <= 6; level++)
                {
                    string tagName = "h" + level;
                    Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tagName);
                    for (int i = 0; i < headings.Length; i++)
                    {
                        Aspose.Html.HTMLElement heading = headings[i] as Aspose.Html.HTMLElement;
                        if (heading != null && !string.IsNullOrEmpty(heading.InnerHTML))
                        {
                            heading.InnerHTML = ToTitleCase(heading.InnerHTML);
                        }
                    }
                }

                // Convert the modified HTMLDocument back to markdown
                string outputPath = "output.md";
                var markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, markdownOptions, outputPath);

                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string ToTitleCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i];
            if (word.Length > 0)
            {
                string firstChar = char.ToUpperInvariant(word[0]).ToString();
                string rest = word.Length > 1 ? word.Substring(1).ToLowerInvariant() : string.Empty;
                words[i] = firstChar + rest;
            }
        }
        return string.Join(' ', words);
    }
}