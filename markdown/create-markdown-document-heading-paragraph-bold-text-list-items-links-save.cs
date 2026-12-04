// Create a markdown document with a heading, a paragraph containing bold text, a list with items containing links, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create an HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create heading <h1>Sample Heading</h1>
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("Sample Heading"));
            body.AppendChild(h1);

            // Create paragraph with bold text: <p>This is a <b>bold</b> paragraph.</p>
            Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            p.AppendChild(doc.CreateTextNode("This is a "));
            Aspose.Html.HTMLElement b = (Aspose.Html.HTMLElement)doc.CreateElement("b");
            b.AppendChild(doc.CreateTextNode("bold"));
            p.AppendChild(b);
            p.AppendChild(doc.CreateTextNode(" paragraph."));
            body.AppendChild(p);

            // Create unordered list with links
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // First list item
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "https://example.com/one");
            a1.AppendChild(doc.CreateTextNode("Link One"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // Second list item
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "https://example.com/two");
            a2.AppendChild(doc.CreateTextNode("Link Two"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Insert the list before the first child of body (if any)
            Aspose.Html.Dom.Node firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the HTML to a temporary file
            string htmlPath = "temp.html";
            doc.Save(htmlPath);

            // Convert the HTML to Markdown and save
            string markdownPath = "output.md";
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, mdOptions, markdownPath);

            // Clean up temporary HTML file
            if (File.Exists(htmlPath))
                File.Delete(htmlPath);

            Console.WriteLine("Markdown document created at: " + Path.GetFullPath(markdownPath));
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}