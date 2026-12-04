// Generate a table of contents based on heading hierarchy and insert it at the top.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Output file path
            string outputPath = "output.html";

            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;

            // Sample headings
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "section1");
            h1.AppendChild(doc.CreateTextNode("Section 1"));
            body.AppendChild(h1);

            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("id", "subsection1-1");
            h2.AppendChild(doc.CreateTextNode("Subsection 1.1"));
            body.AppendChild(h2);

            Aspose.Html.HTMLHeadingElement h2b = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2b.SetAttribute("id", "subsection1-2");
            h2b.AppendChild(doc.CreateTextNode("Subsection 1.2"));
            body.AppendChild(h2b);

            Aspose.Html.HTMLHeadingElement h3 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h3");
            h3.SetAttribute("id", "subsubsection1-2-1");
            h3.AppendChild(doc.CreateTextNode("Sub‑subsection 1.2.1"));
            body.AppendChild(h3);

            // Build Table of Contents based on heading hierarchy
            Aspose.Html.Collections.NodeList headings = doc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            Aspose.Html.HTMLElement tocRoot = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            Stack<Aspose.Html.HTMLElement> ulStack = new Stack<Aspose.Html.HTMLElement>();
            ulStack.Push(tocRoot);
            int previousLevel = 1;

            for (int i = 0; i < headings.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                string tag = element.TagName.ToLower(); // e.g., "h2"
                int level = int.Parse(tag.Substring(1)); // 1..6

                // Ensure the heading has an id for linking
                string id = element.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                {
                    id = "heading_" + Guid.NewGuid().ToString("N");
                    element.SetAttribute("id", id);
                }

                // Adjust the UL stack to match the current heading level
                while (ulStack.Count > level)
                {
                    ulStack.Pop();
                }
                while (ulStack.Count < level)
                {
                    // Create a new nested UL under the last LI of the current UL
                    Aspose.Html.HTMLElement parentUl = ulStack.Peek();
                    Aspose.Html.HTMLElement lastLi = (Aspose.Html.HTMLElement)parentUl.LastChild;
                    if (lastLi == null || lastLi.TagName.ToLower() != "li")
                    {
                        // If there is no preceding LI, create a placeholder one
                        lastLi = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                        parentUl.AppendChild(lastLi);
                    }
                    Aspose.Html.HTMLElement newUl = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
                    lastLi.AppendChild(newUl);
                    ulStack.Push(newUl);
                }

                // Create list item with link to the heading
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                Aspose.Html.HTMLAnchorElement a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#" + id);
                a.AppendChild(doc.CreateTextNode(element.TextContent.Trim()));
                li.AppendChild(a);
                ulStack.Peek().AppendChild(li);

                previousLevel = level;
            }

            // Insert the TOC at the top of the body
            Aspose.Html.Dom.Node firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(tocRoot, firstChild);
            else
                body.AppendChild(tocRoot);

            // Save the document
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}