// Write a Markdown file with blockquotes and convert to HTML preserving blockquote formatting via Converter.ConvertMarkdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.html";

            string markdownContent = @"
# Sample Document

> This is a blockquote.
> It can span multiple lines.

> Another blockquote with **markdown** *formatting*.

Regular paragraph text.

> Nested blockquote:
> > Inner quote.
";

            File.WriteAllText(sourcePath, markdownContent);

            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, savePath);

            Console.WriteLine("Conversion completed. HTML saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}