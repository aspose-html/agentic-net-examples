// Load a markdown file, replace a word in a paragraph with an InlineLink node pointing to "https://example.org", and save.

using System;
using System.IO;
using System.Text;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "This is a sample paragraph with the word target.";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            byte[] markdownBytes = Encoding.UTF8.GetBytes(File.ReadAllText(inputPath));
            var stream = new MemoryStream(markdownBytes);
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length > 0)
            {
                Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)paragraphs[0];
                string html = paragraph.InnerHTML;
                string newHtml = html.Replace("target", "<a href=\"https://example.org\">target</a>");
                paragraph.InnerHTML = newHtml;
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}