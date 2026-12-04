// Insert a table of contents at placeholder id "toc" using a task-local DOM table-of-contents builder and save HTML.

using System;
using System.IO;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with headings and a placeholder for TOC
            string htmlContent = @"
                <html>
                <head><title>Sample Document</title></head>
                <body>
                    <div id='toc'></div>
                    <h1>Introduction</h1>
                    <p>Welcome to the sample document.</p>
                    <h2>Section One</h2>
                    <p>Details of section one.</p>
                    <h3>Subsection A</h3>
                    <p>More details.</p>
                    <h2>Section Two</h2>
                    <p>Details of section two.</p>
                </body>
                </html>";

            // Load the document from the string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var body = doc.Body;

            // Create the TOC container (ul)
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // Find all heading elements (h1-h6)
            var headings = doc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            int index = 1;
            foreach (Node node in headings)
            {
                var heading = (Aspose.Html.HTMLHeadingElement)node;

                // Ensure each heading has an id
                string headingId = heading.GetAttribute("id");
                if (string.IsNullOrEmpty(headingId))
                {
                    headingId = "heading-" + index;
                    heading.SetAttribute("id", headingId);
                }

                // Create list item with link to the heading
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#" + headingId);
                a.AppendChild(doc.CreateTextNode(heading.TextContent));
                li.AppendChild(a);
                ul.AppendChild(li);

                index++;
            }

            // Locate the placeholder element with id 'toc'
            var tocPlaceholder = doc.GetElementById("toc");
            if (tocPlaceholder != null)
            {
                // Clear any existing children
                while (tocPlaceholder.FirstChild != null)
                {
                    tocPlaceholder.RemoveChild(tocPlaceholder.FirstChild);
                }
                // Insert the generated TOC
                tocPlaceholder.AppendChild(ul);
            }

            // Save the modified HTML to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            doc.Save(outputPath);
            Console.WriteLine($"HTML document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}