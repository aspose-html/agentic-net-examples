// Convert a Markdown file to a PNG applying custom CSS that sets background to light gray through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            string sourcePath = Path.Combine(outputDir, "sample.md");
            string markdownContent = "# Hello World\r\nThis is a sample markdown.";
            File.WriteAllText(sourcePath, markdownContent);

            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                Aspose.Html.HTMLStyleElement style = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                style.TextContent = "body { background-color: lightgray; }";
                head.AppendChild(style);

                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

                string savePath = Path.Combine(outputDir, "output.png");
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
                Console.WriteLine("Conversion completed. PNG saved at " + savePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}