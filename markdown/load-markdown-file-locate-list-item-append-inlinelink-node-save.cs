// Load a markdown file, locate a list item, append an InlineLink node to it, and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Sample\n\n- Item 1\n- Item 2");
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            Aspose.Html.Dom.Element listItem = document.QuerySelector("li") as Aspose.Html.Dom.Element;
            if (listItem != null)
            {
                Aspose.Html.HTMLAnchorElement anchor = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
                anchor.SetAttribute("href", "https://example.com");
                anchor.TextContent = "Link";
                listItem.AppendChild(anchor);
            }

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