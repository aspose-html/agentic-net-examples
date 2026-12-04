// Create a reusable extension method that wraps ConvertMarkdown and returns an HTMLDocument for further processing.

using System;
using System.IO;
using System.Text;

public static class MarkdownExtensions
{
    public static Aspose.Html.HTMLDocument ConvertToHtmlDocument(this string markdown, string baseUri = "about:blank")
    {
        using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
        {
            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, baseUri);
            return document;
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string markdown = "# Sample Title\n\nThis is a **markdown** text.";
            var document = markdown.ConvertToHtmlDocument();

            var head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            var style = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
            style.TextContent = "body { font-family: Arial; }";
            head.AppendChild(style);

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