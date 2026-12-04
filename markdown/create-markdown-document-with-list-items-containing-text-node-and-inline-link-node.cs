// Create a markdown document where each list item includes a Text node and an InlineLink node, then save.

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

            // Create an unordered list
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // First list item with text and inline link
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.Dom.Text text1 = doc.CreateTextNode("First item ");
            Aspose.Html.HTMLAnchorElement a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "https://example.com/1");
            a1.AppendChild(doc.CreateTextNode("link1"));
            li1.AppendChild(text1);
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // Second list item with text and inline link
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.Dom.Text text2 = doc.CreateTextNode("Second item ");
            Aspose.Html.HTMLAnchorElement a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "https://example.com/2");
            a2.AppendChild(doc.CreateTextNode("link2"));
            li2.AppendChild(text2);
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Append the list to the document body
            body.AppendChild(ul);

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