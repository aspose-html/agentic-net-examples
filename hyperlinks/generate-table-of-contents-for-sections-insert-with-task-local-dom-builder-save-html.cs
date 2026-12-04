// Generate a table of contents for sections and insert it with a task-local DOM table-of-contents builder, then save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            // Add sample headings with IDs
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "section1");
            h1.AppendChild(doc.CreateTextNode("Section 1"));
            body.AppendChild(h1);

            var h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("id", "subsection1");
            h2.AppendChild(doc.CreateTextNode("Subsection 1.1"));
            body.AppendChild(h2);

            var h1b = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1b.SetAttribute("id", "section2");
            h1b.AppendChild(doc.CreateTextNode("Section 2"));
            body.AppendChild(h1b);

            // Build a table of contents (TOC)
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            void AddTocEntry(string id, string text)
            {
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#" + id);
                a.AppendChild(doc.CreateTextNode(text));
                li.AppendChild(a);
                ul.AppendChild(li);
            }

            // Process H1 headings
            var h1Collection = doc.GetElementsByTagName("h1");
            for (int i = 0; i < h1Collection.Length; i++)
            {
                var heading = h1Collection[i] as Aspose.Html.HTMLHeadingElement;
                if (heading != null)
                {
                    var id = heading.GetAttribute("id");
                    var text = heading.TextContent;
                    AddTocEntry(id, text);
                }
            }

            // Process H2 headings (indented)
            var h2Collection = doc.GetElementsByTagName("h2");
            for (int i = 0; i < h2Collection.Length; i++)
            {
                var heading = h2Collection[i] as Aspose.Html.HTMLHeadingElement;
                if (heading != null)
                {
                    var id = heading.GetAttribute("id");
                    var text = heading.TextContent;
                    AddTocEntry(id, "  " + text);
                }
            }

            // Insert TOC at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the modified document
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}