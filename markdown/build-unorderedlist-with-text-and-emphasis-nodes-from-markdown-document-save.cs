// For a supplied Markdown document, build an UnorderedList where each item contains a Text node and an Emphasis node, then save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = @"
- First item
- Second item
";

            // Convert markdown to HTMLDocument
            var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown));
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create an unordered list
            Aspose.Html.HTMLElement ul = document.CreateElement("ul") as Aspose.Html.HTMLElement;

            // First list item
            Aspose.Html.HTMLElement li1 = document.CreateElement("li") as Aspose.Html.HTMLElement;
            Aspose.Html.Dom.Text text1 = document.CreateTextNode("First item ");
            Aspose.Html.HTMLElement em1 = document.CreateElement("em") as Aspose.Html.HTMLElement;
            Aspose.Html.Dom.Text emText1 = document.CreateTextNode("emphasized");
            em1.AppendChild(emText1);
            li1.AppendChild(text1);
            li1.AppendChild(em1);
            ul.AppendChild(li1);

            // Second list item
            Aspose.Html.HTMLElement li2 = document.CreateElement("li") as Aspose.Html.HTMLElement;
            Aspose.Html.Dom.Text text2 = document.CreateTextNode("Second item ");
            Aspose.Html.HTMLElement em2 = document.CreateElement("em") as Aspose.Html.HTMLElement;
            Aspose.Html.Dom.Text emText2 = document.CreateTextNode("emphasized");
            em2.AppendChild(emText2);
            li2.AppendChild(text2);
            li2.AppendChild(em2);
            ul.AppendChild(li2);

            // Append the list to the body
            body.AppendChild(ul);

            // Save the resulting HTML
            string outputPath = "output.html";
            document.Save(outputPath);

            // Output information
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}