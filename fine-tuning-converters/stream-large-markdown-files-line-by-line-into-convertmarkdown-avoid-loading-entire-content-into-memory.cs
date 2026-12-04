// Stream large Markdown files line by line into ConvertMarkdown to avoid loading the entire content into memory.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.md");
            string[] markdownLines = new[]
            {
                "# Sample Title",
                "",
                "This is a **bold** text and this is *italic*.",
                "",
                "- Item 1",
                "- Item 2",
                "- Item 3"
            };
            File.WriteAllLines(inputPath, markdownLines, Encoding.UTF8);

            // Define output HTML path
            string outputPath = Path.Combine(Path.GetTempPath(), "output.html");

            // Stream the markdown file directly to the converter
            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Ensure <head> element exists
                Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Add a simple style
                Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                styleElement.TextContent = "body { font-family: Arial, sans-serif; margin: 20px; }";
                head.AppendChild(styleElement);

                // Save the resulting HTML
                document.Save(outputPath);
                Console.WriteLine(document.DocumentElement.OuterHTML);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}