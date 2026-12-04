// Populate the new toc-container with links using a task-local DOM table-of-contents builder and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Output file path
            string outputPath = "output.html";

            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            // Create sample headings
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

            // Create TOC container
            var tocDiv = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            tocDiv.SetAttribute("id", "toc-container");

            // Insert TOC container at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(tocDiv, firstChild);
            else
                body.AppendChild(tocDiv);

            // Build TOC list
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // Helper to process a collection of headings
            void AddHeadingsToToc(Aspose.Html.Collections.HTMLCollection headings)
            {
                for (int i = 0; i < headings.Length; i++)
                {
                    var heading = headings[i] as Aspose.Html.Dom.Element;
                    if (heading == null) continue;

                    string id = heading.GetAttribute("id");
                    string text = heading.TextContent?.Trim() ?? string.Empty;
                    if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(text))
                        continue;

                    var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                    var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                    a.SetAttribute("href", "#" + id);
                    a.AppendChild(doc.CreateTextNode(text));
                    li.AppendChild(a);
                    ul.AppendChild(li);
                }
            }

            // Process h1 and h2 elements
            var h1Collection = doc.GetElementsByTagName("h1");
            var h2Collection = doc.GetElementsByTagName("h2");
            AddHeadingsToToc(h1Collection);
            AddHeadingsToToc(h2Collection);

            // Append the TOC list to the container
            tocDiv.AppendChild(ul);

            // Save the document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}