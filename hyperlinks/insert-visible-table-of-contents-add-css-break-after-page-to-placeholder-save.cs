// Insert visible table of contents and add CSS break-after: page to placeholder, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a placeholder and headings
            string htmlContent = @"
<html>
<head><title>Sample Document</title></head>
<body>
<div id=""placeholder""></div>
<h1>Section 1</h1>
<p>Content of section 1.</p>
<h2>Subsection 1.1</h2>
<p>Content of subsection 1.1.</p>
<h1>Section 2</h1>
<p>Content of section 2.</p>
</body>
</html>";

            // Load the document from the inline HTML string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Add CSS break-after: page to the placeholder element
            var placeholder = document.QuerySelector("#placeholder");
            if (placeholder != null)
            {
                placeholder.SetAttribute("style", "break-after: page;");
            }

            // Create a container for the Table of Contents
            var tocDiv = document.CreateElement("div");
            tocDiv.SetAttribute("id", "toc");
            tocDiv.SetAttribute("style", "margin-bottom:20px;");

            var tocTitle = document.CreateElement("h2");
            tocTitle.TextContent = "Table of Contents";
            tocDiv.AppendChild(tocTitle);

            var ul = document.CreateElement("ul");
            tocDiv.AppendChild(ul);

            // Build TOC entries from <h1> headings
            var headings = document.GetElementsByTagName("h1");
            int headingIndex = 1;
            foreach (Aspose.Html.Dom.Node node in headings)
            {
                var heading = node as Aspose.Html.Dom.Element;
                if (heading == null) continue;

                // Ensure each heading has a unique id
                string headingId;
                if (heading.HasAttribute("id"))
                {
                    headingId = heading.GetAttribute("id");
                }
                else
                {
                    headingId = "heading" + headingIndex;
                    heading.SetAttribute("id", headingId);
                }

                // Create list item with link to the heading
                var li = document.CreateElement("li");
                var a = document.CreateElement("a");
                a.SetAttribute("href", "#" + headingId);
                a.TextContent = heading.TextContent;
                li.AppendChild(a);
                ul.AppendChild(li);

                headingIndex++;
            }

            // Insert the TOC at the beginning of the body
            var body = document.QuerySelector("body");
            if (body != null && body.FirstChild != null)
            {
                body.InsertBefore(tocDiv, body.FirstChild);
            }
            else if (body != null)
            {
                body.AppendChild(tocDiv);
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}