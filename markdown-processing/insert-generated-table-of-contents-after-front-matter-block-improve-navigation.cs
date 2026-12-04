// Insert a generated table of contents after the front‑matter block to improve navigation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            // Front‑matter heading
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "front-matter");
            h1.AppendChild(doc.CreateTextNode("Document Title"));
            body.AppendChild(h1);

            // Sample sections
            for (int i = 1; i <= 3; i++)
            {
                var h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
                string headingId = $"section{i}";
                h2.SetAttribute("id", headingId);
                h2.AppendChild(doc.CreateTextNode($"Section {i}"));
                body.AppendChild(h2);

                var p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
                p.AppendChild(doc.CreateTextNode($"Content for section {i}."));
                body.AppendChild(p);
            }

            // Generate Table of Contents
            var tocUl = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            var h2Collection = doc.GetElementsByTagName("h2");
            for (int i = 0; i < h2Collection.Length; i++)
            {
                var heading = (Aspose.Html.HTMLHeadingElement)h2Collection[i];
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", $"#{heading.GetAttribute("id")}");
                a.AppendChild(doc.CreateTextNode(heading.TextContent));
                li.AppendChild(a);
                tocUl.AppendChild(li);
            }

            // Insert TOC after front‑matter
            var firstChild = body.FirstChild;
            if (firstChild != null && firstChild.NextSibling != null)
                body.InsertBefore(tocUl, firstChild.NextSibling);
            else
                body.AppendChild(tocUl);

            doc.Save(outputPath);
            Console.WriteLine($"HTML document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}