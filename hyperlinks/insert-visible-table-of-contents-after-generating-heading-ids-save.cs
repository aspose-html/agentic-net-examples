// Insert visible table of contents after generating heading IDs, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = doc.Body;

            // Create headings with IDs
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "section1");
            h1.AppendChild(doc.CreateTextNode("Section 1"));
            body.AppendChild(h1);

            var h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("id", "subsection1");
            h2.AppendChild(doc.CreateTextNode("Subsection 1.1"));
            body.AppendChild(h2);

            var h3 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h3.SetAttribute("id", "section2");
            h3.AppendChild(doc.CreateTextNode("Section 2"));
            body.AppendChild(h3);

            // Build Table of Contents (TOC)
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

            AddTocEntry("section1", "Section 1");
            AddTocEntry("subsection1", "Subsection 1.1");
            AddTocEntry("section2", "Section 2");

            // Insert TOC at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}