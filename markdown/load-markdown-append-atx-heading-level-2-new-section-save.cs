// Load a markdown file, append a new ATX heading level 2 with text "New Section" at the end, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Title\n\nSome content.");
            }

            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                var document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                var body = document.Body;
                var h2 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h2");
                var txtNode = document.CreateTextNode("New Section");
                h2.AppendChild(txtNode);
                body.AppendChild(h2);

                Aspose.Html.Converters.Converter.ConvertHTML(document, new Aspose.Html.Saving.MarkdownSaveOptions(), outputPath);
            }

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}