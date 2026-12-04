// Insert visible table of contents into element with id "toc-placeholder" and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"toc-placeholder\"></div><h1>Heading 1</h1><h2>Heading 2</h2><h3>Heading 3</h3></body></html>";
            string outputPath = "output.html";

            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var placeholder = doc.GetElementById("toc-placeholder") as Aspose.Html.HTMLElement;
            if (placeholder == null)
            {
                Console.WriteLine("Placeholder element not found.");
                return;
            }

            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            foreach (var tag in headingTags)
            {
                var headings = doc.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    var heading = (Aspose.Html.HTMLHeadingElement)headings[i];
                    var id = heading.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        id = "heading-" + Guid.NewGuid().ToString("N");
                        heading.SetAttribute("id", id);
                    }

                    var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                    var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                    a.SetAttribute("href", "#" + id);
                    a.AppendChild(doc.CreateTextNode(heading.TextContent));
                    li.AppendChild(a);
                    ul.AppendChild(li);
                }
            }

            placeholder.AppendChild(ul);
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}