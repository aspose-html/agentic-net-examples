// For a supplied Markdown document, create a document with an ATX heading level 1, a paragraph, and an unordered list, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "document.md";
            string outputPath = "output.html";

            // Create a sample Markdown file
            File.WriteAllText(sourcePath, "# Sample Markdown\n\nSample paragraph.\n\n- First\n- Second");

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create and append an H1 heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            Aspose.Html.Dom.Text txtH1 = doc.CreateTextNode("Generated Heading");
            h1.AppendChild(txtH1);
            body.AppendChild(h1);

            // Create and append a paragraph
            Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            Aspose.Html.Dom.Text txtP = doc.CreateTextNode("Generated paragraph.");
            p.AppendChild(txtP);
            body.AppendChild(p);

            // Create an unordered list with two items
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.Dom.Text txtLi1 = doc.CreateTextNode("Item A");
            li1.AppendChild(txtLi1);
            ul.AppendChild(li1);

            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.Dom.Text txtLi2 = doc.CreateTextNode("Item B");
            li2.AppendChild(txtLi2);
            ul.AppendChild(li2);

            body.AppendChild(ul);

            // Save the resulting HTML document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}