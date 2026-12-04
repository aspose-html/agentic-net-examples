// For a supplied Markdown document, remove an InlineLink node from a paragraph using RemoveChild and then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleContent = "This is a paragraph with a [link](https://example.com) inside.";
                File.WriteAllText(inputPath, sampleContent);
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            Aspose.Html.Dom.Element link = document.QuerySelector("p a");
            if (link != null && link.ParentNode != null)
            {
                Aspose.Html.Dom.Node paragraph = link.ParentNode;
                paragraph.RemoveChild(link);
            }

            document.Save(outputPath);
            Console.WriteLine("Modified document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}