// Load HTML, collect headings, generate IDs, insert TOC, insert PDF bookmarks, then convert to PDF, save.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = @"
                <html>
                <head><title>Sample Document</title></head>
                <body>
                    <h1>Introduction</h1>
                    <p>Welcome to the sample document.</p>
                    <h2>Overview</h2>
                    <p>Details about the overview.</p>
                    <h2>Details</h2>
                    <h3>Subsection A</h3>
                    <h3>Subsection B</h3>
                </body>
                </html>";

            // Load HTML from string (inline) with a dummy base URI
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Create TOC container
            var nav = (Aspose.Html.HTMLElement)document.CreateElement("nav");
            nav.SetAttribute("id", "toc");
            var tocList = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            nav.AppendChild(tocList);

            // Insert TOC at the beginning of the body
            var body = document.Body;
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(nav, firstChild);
            else
                body.AppendChild(nav);

            // Collect headings (h1-h6), assign IDs, and build TOC entries
            for (int level = 1; level <= 6; level++)
            {
                string tagName = "h" + level;
                HTMLCollection headings = document.GetElementsByTagName(tagName);
                foreach (Node node in headings)
                {
                    var heading = (Aspose.Html.HTMLHeadingElement)node;

                    // Generate a simple ID based on heading text
                    string rawText = heading.TextContent.Trim();
                    string id = rawText.Replace(' ', '-').Replace("\t", "-");
                    if (string.IsNullOrEmpty(id))
                        id = "heading-" + Guid.NewGuid().ToString("N");
                    heading.SetAttribute("id", id);

                    // Create TOC entry
                    var li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                    var a = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
                    a.SetAttribute("href", "#" + id);
                    a.AppendChild(document.CreateTextNode(rawText));
                    li.AppendChild(a);
                    tocList.AppendChild(li);
                }
            }

            // Prepare output paths
            string outputDir = Directory.GetCurrentDirectory();
            string pdfPath = Path.Combine(outputDir, "output.pdf");

            // Convert modified HTML document to PDF
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, pdfPath);

            Console.WriteLine("PDF saved to: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}