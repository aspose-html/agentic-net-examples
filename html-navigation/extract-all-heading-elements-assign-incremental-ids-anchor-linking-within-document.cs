// Extract all heading elements and assign incremental IDs for anchor linking within the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><head><title>Sample</title></head><body><h1>Title</h1><p>Paragraph.</p><h2>Section</h2><h3>Subsection</h3></body></html>";
            var doc = new Aspose.Html.HTMLDocument(html, "about:blank");
            var body = doc.Body;

            var headingTags = new[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            var headings = new System.Collections.Generic.List<Aspose.Html.HTMLHeadingElement>();
            foreach (var tag in headingTags)
            {
                var collection = doc.GetElementsByTagName(tag);
                for (int i = 0; i < collection.Length; i++)
                {
                    var heading = collection[i] as Aspose.Html.HTMLHeadingElement;
                    if (heading != null)
                    {
                        headings.Add(heading);
                    }
                }
            }

            int id = 1;
            foreach (var heading in headings)
            {
                string headingId = "heading" + id;
                heading.SetAttribute("id", headingId);
                id++;
            }

            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            id = 1;
            foreach (var heading in headings)
            {
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                string headingId = "heading" + id;
                a.SetAttribute("href", "#" + headingId);
                a.AppendChild(doc.CreateTextNode(heading.TextContent ?? ""));
                li.AppendChild(a);
                ul.AppendChild(li);
                id++;
            }

            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}