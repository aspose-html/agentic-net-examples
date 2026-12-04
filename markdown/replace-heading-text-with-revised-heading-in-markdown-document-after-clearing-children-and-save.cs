// For a supplied Markdown document, replace a heading's Text node with new Text "Revised Heading" after clearing children, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Original Heading\n\nSome content.");
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            Aspose.Html.Collections.HTMLCollection headings = document.Body.GetElementsByTagName("h1");
            if (headings.Length > 0)
            {
                Aspose.Html.HTMLHeadingElement heading = (Aspose.Html.HTMLHeadingElement)headings[0];

                while (heading.FirstChild != null)
                {
                    heading.RemoveChild(heading.FirstChild);
                }

                Aspose.Html.Dom.Text newText = document.CreateTextNode("Revised Heading");
                heading.AppendChild(newText);
            }

            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}