// Create a markdown document with multiple headings each followed by a paragraph and a list, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            // Create an HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;

            // First heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("First Heading"));
            body.AppendChild(h1);

            // First paragraph
            Aspose.Html.HTMLParagraphElement p1 = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            p1.AppendChild(doc.CreateTextNode("This is the first paragraph."));
            body.AppendChild(p1);

            // First list
            Aspose.Html.HTMLElement ul1 = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li1.AppendChild(doc.CreateTextNode("Item 1"));
            ul1.AppendChild(li1);
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li2.AppendChild(doc.CreateTextNode("Item 2"));
            ul1.AppendChild(li2);
            body.AppendChild(ul1);

            // Second heading
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.AppendChild(doc.CreateTextNode("Second Heading"));
            body.AppendChild(h2);

            // Second paragraph
            Aspose.Html.HTMLParagraphElement p2 = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            p2.AppendChild(doc.CreateTextNode("This is the second paragraph."));
            body.AppendChild(p2);

            // Second list
            Aspose.Html.HTMLElement ul2 = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            Aspose.Html.HTMLElement li3 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li3.AppendChild(doc.CreateTextNode("Item A"));
            ul2.AppendChild(li3);
            Aspose.Html.HTMLElement li4 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li4.AppendChild(doc.CreateTextNode("Item B"));
            ul2.AppendChild(li4);
            body.AppendChild(ul2);

            // Convert the HTML document to Markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(doc, mdOptions, outputPath);

            Console.WriteLine("Markdown document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}