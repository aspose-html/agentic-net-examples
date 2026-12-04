// Write a Markdown file with an ordered list and convert to HTML using Converter.ConvertMarkdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.md";
            string outputPath = "output.html";
            string markdownContent = "1. First item\r\n2. Second item\r\n3. Third item";
            File.WriteAllText(sourcePath, markdownContent);
            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, outputPath);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            Console.WriteLine(File.ReadAllText(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}