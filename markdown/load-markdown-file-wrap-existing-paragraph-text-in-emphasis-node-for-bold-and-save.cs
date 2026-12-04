// Load a markdown file, wrap existing paragraph text in an Emphasis node for bold and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string markdownPath = "sample.md";
            string outputPath = "output.html";

            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a paragraph.\n\nAnother paragraph.");
            }

            using (var stream = new MemoryStream(File.ReadAllBytes(markdownPath)))
            {
                var document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                var paragraphs = document.GetElementsByTagName("p");
                for (int i = 0; i < paragraphs.Length; i++)
                {
                    var paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[i];
                    if (paragraph.HasChildNodes())
                    {
                        var firstChild = paragraph.FirstChild;
                        if (firstChild.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                        {
                            var strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
                            paragraph.ReplaceChild(strong, firstChild);
                            strong.AppendChild(firstChild);
                        }
                    }
                }

                document.Save(outputPath);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}