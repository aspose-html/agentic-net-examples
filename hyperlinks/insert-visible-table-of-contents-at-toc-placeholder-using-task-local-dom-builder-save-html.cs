// Insert a visible table of contents at element id "toc-placeholder" using a task-local DOM table-of-contents builder and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a placeholder for TOC and some headings
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                 "<div id=\"toc-placeholder\"></div>" +
                                 "<h1>Section 1</h1><p>Content of section 1.</p>" +
                                 "<h2>Subsection 1.1</h2><p>Details of subsection.</p>" +
                                 "<h1>Section 2</h1><p>Content of section 2.</p>" +
                                 "</body></html>";

            // Load HTML into a document (inline content)
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Locate the TOC placeholder element
            var placeholder = (Aspose.Html.HTMLElement)doc.GetElementById("toc-placeholder");
            if (placeholder == null)
                throw new InvalidOperationException("TOC placeholder element not found.");

            // Create a <ul> element to hold the TOC entries
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // Select all heading elements (h1–h6)
            Aspose.Html.Collections.NodeList headingNodes = doc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            for (int i = 0; i < headingNodes.Length; i++)
            {
                var heading = (Aspose.Html.Dom.Element)headingNodes[i];

                // Ensure each heading has an id for linking
                string headingId = heading.GetAttribute("id");
                if (string.IsNullOrEmpty(headingId))
                {
                    headingId = "heading-" + i;
                    heading.SetAttribute("id", headingId);
                }

                // Create <li><a href="#id">Heading Text</a></li>
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#" + headingId);
                a.AppendChild(doc.CreateTextNode(heading.TextContent));

                li.AppendChild(a);
                ul.AppendChild(li);
            }

            // Insert the generated TOC into the placeholder
            placeholder.AppendChild(ul);

            // Save the modified HTML to a file
            string outputPath = "output.html";
            doc.Save(outputPath);

            Console.WriteLine($"HTML with TOC saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}