// Sort headings by level, generate a nested ordered list, insert as <nav id="toc">, and save HTML.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                <head><title>Sample</title></head>
                <body>
                    <h1>Chapter 1</h1>
                    <p>Some text.</p>
                    <h2>Section 1.1</h2>
                    <h3>Subsection 1.1.1</h3>
                    <h2>Section 1.2</h2>
                    <h1>Chapter 2</h1>
                    <h2>Section 2.1</h2>
                </body>
                </html>";

            // Load document from string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var body = doc.Body;

            // Create <nav id="toc"><ol>...</ol></nav>
            var nav = (Aspose.Html.HTMLElement)doc.CreateElement("nav");
            nav.SetAttribute("id", "toc");
            var rootOl = (Aspose.Html.HTMLElement)doc.CreateElement("ol");
            nav.AppendChild(rootOl);

            // Stack to keep track of current <ol> and its level
            var olStack = new Stack<Tuple<Aspose.Html.HTMLElement, int>>();
            olStack.Push(Tuple.Create(rootOl, 0));

            Aspose.Html.HTMLElement previousLi = null;
            int previousLevel = 0;

            // Select all heading elements
            var headings = doc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            foreach (Aspose.Html.Dom.Node node in headings)
            {
                var heading = (Aspose.Html.HTMLHeadingElement)node;
                string tag = heading.TagName.ToLower(); // e.g., "h2"
                int level = int.Parse(tag.Substring(1)); // numeric level

                // Ensure heading has an id for linking
                string headingId = heading.GetAttribute("id");
                if (string.IsNullOrEmpty(headingId))
                {
                    headingId = "heading-" + Guid.NewGuid().ToString("N");
                    heading.SetAttribute("id", headingId);
                }

                // Determine the parent <ol> for this heading
                Aspose.Html.HTMLElement parentOl;

                if (level > previousLevel && previousLi != null)
                {
                    // Deeper level: create a new <ol> inside previous <li>
                    var newOl = (Aspose.Html.HTMLElement)doc.CreateElement("ol");
                    previousLi.AppendChild(newOl);
                    olStack.Push(Tuple.Create(newOl, level));
                    parentOl = newOl;
                }
                else if (level == previousLevel)
                {
                    // Same level: use current top <ol>
                    parentOl = olStack.Peek().Item1;
                }
                else // level < previousLevel
                {
                    // Ascend the stack to appropriate level
                    while (olStack.Count > 0 && olStack.Peek().Item2 >= level)
                    {
                        olStack.Pop();
                    }
                    parentOl = olStack.Peek().Item1;
                }

                // Create list item with link to heading
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#" + headingId);
                a.AppendChild(doc.CreateTextNode(heading.TextContent.Trim()));
                li.AppendChild(a);
                parentOl.AppendChild(li);

                // Update trackers
                previousLi = li;
                previousLevel = level;
            }

            // Insert the TOC navigation at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(nav, firstChild);
            else
                body.AppendChild(nav);

            // Save the modified HTML
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            doc.Save(outputPath);
            Console.WriteLine("HTML with TOC saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}