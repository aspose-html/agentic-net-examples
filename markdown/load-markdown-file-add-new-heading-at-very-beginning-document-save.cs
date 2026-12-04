// Load a markdown file, add a new heading at the very beginning of the document and save.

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
                // Convert Markdown to HTMLDocument
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Create new heading element
                Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)htmlDoc.CreateElement("h1");
                Aspose.Html.Dom.Text txt = htmlDoc.CreateTextNode("New Heading");
                h1.AppendChild(txt);

                // Insert heading at the beginning of the body
                Aspose.Html.Dom.Node firstChild = htmlDoc.Body.FirstChild;
                if (firstChild != null)
                {
                    htmlDoc.Body.InsertBefore(h1, firstChild);
                }
                else
                {
                    htmlDoc.Body.AppendChild(h1);
                }

                // Save the modified document back to Markdown
                Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputPath);
            }

            Console.WriteLine("Markdown file updated and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}