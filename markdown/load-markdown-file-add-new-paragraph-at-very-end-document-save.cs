// Load a markdown file, add a new paragraph at the very end of the document and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string outputPath = "output.html";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Markdown\n\nThis is a sample markdown file.");
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            Aspose.Html.HTMLElement body = document.Body;
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("This is a new paragraph added at the end.");
            paragraph.AppendChild(textNode);
            body.AppendChild(paragraph);
            document.Save(outputPath);

            Console.WriteLine($"Markdown converted and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}