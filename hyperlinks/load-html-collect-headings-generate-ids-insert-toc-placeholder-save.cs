// Load HTML, collect headings, generate IDs, insert TOC placeholder, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Welcome</h1><h2>Introduction</h2><h2>Details</h2></body></html>";
            // Load HTML document from string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var body = doc.Body;

            // Collect all heading elements (h1, h2, h3)
            var headings = new System.Collections.Generic.List<Aspose.Html.HTMLHeadingElement>();

            // Helper to add headings of a specific tag
            void AddHeadings(string tagName)
            {
                Aspose.Html.Collections.HTMLCollection collection = doc.GetElementsByTagName(tagName);
                for (int i = 0; i < collection.Length; i++)
                {
                    var heading = collection[i] as Aspose.Html.HTMLHeadingElement;
                    if (heading != null)
                    {
                        headings.Add(heading);
                    }
                }
            }

            AddHeadings("h1");
            AddHeadings("h2");
            AddHeadings("h3");

            // Generate IDs and build TOC list
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            for (int i = 0; i < headings.Count; i++)
            {
                var heading = headings[i];
                string id = "heading-" + (i + 1);
                heading.SetAttribute("id", id);

                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#" + id);
                string linkText = heading.TextContent ?? ("Heading " + (i + 1));
                a.AppendChild(doc.CreateTextNode(linkText));
                li.AppendChild(a);
                ul.AppendChild(li);
            }

            // Insert TOC placeholder at the beginning of the body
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
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}