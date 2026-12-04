// Write a Markdown file with headings and convert it to HTML using Converter.ConvertMarkdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string markdownContent = "# Title\n\nSome **bold** text.\n\n## Subtitle\n\n- Item 1\n- Item 2";
            File.WriteAllText(sourcePath, markdownContent);

            string savePath = "output.html";
            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, savePath);

            string html = File.ReadAllText(savePath);
            Console.WriteLine(html);
            Console.WriteLine("Conversion completed. HTML saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}