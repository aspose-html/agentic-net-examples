// Update each TOC <a> href to match its heading id using SetAttribute, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<html><body>" +
                          @"<ul id='toc'>" +
                          @"<li><a>Section 1</a></li>" +
                          @"<li><a>Section 2</a></li>" +
                          @"</ul>" +
                          @"<h2 id='sec1'>Section 1</h2>" +
                          @"<p>Content 1</p>" +
                          @"<h2 id='sec2'>Section 2</h2>" +
                          @"<p>Content 2</p>" +
                          @"</body></html>";

            var doc = new Aspose.Html.HTMLDocument(html, "about:blank");

            var headingCollection = doc.GetElementsByTagName("h2");
            var headingMap = new System.Collections.Generic.Dictionary<string, string>();
            for (int i = 0; i < headingCollection.Length; i++)
            {
                var heading = headingCollection[i] as Aspose.Html.HTMLHeadingElement;
                if (heading != null)
                {
                    string id = heading.GetAttribute("id");
                    string text = heading.TextContent != null ? heading.TextContent.Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(text))
                    {
                        headingMap[text] = id;
                    }
                }
            }

            var anchorCollection = doc.GetElementsByTagName("a");
            for (int i = 0; i < anchorCollection.Length; i++)
            {
                var anchor = anchorCollection[i] as Aspose.Html.HTMLAnchorElement;
                if (anchor != null)
                {
                    string linkText = anchor.TextContent != null ? anchor.TextContent.Trim() : string.Empty;
                    if (headingMap.TryGetValue(linkText, out string headingId))
                    {
                        anchor.SetAttribute("href", "#" + headingId);
                    }
                }
            }

            string outputPath = "output.html";
            doc.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}