// Insert TOC and PDF bookmarks into page.html, then convert to PDF and save as page_with_navigation.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "page_with_navigation.pdf";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Page</title></head>
<body>
<h1>Introduction</h1>
<p>Welcome to the sample page.</p>
<h2>Section One</h2>
<p>Details of section one.</p>
<h2>Section Two</h2>
<p>Details of section two.</p>
<h3>Subsection</h3>
<p>More details.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create TOC container
            HTMLElement nav = (HTMLElement)document.CreateElement("nav");
            HTMLElement ul = (HTMLElement)document.CreateElement("ul");
            nav.AppendChild(ul);

            // Select all heading elements (h1-h6)
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            int headingIndex = 1;
            for (int i = 0; i < headings.Length; i++)
            {
                Node node = headings[i];
                if (node is HTMLElement heading)
                {
                    // Ensure the heading has an id
                    string headingId = "heading_" + headingIndex;
                    heading.SetAttribute("id", headingId);
                    headingIndex++;

                    // Create list item with link
                    HTMLElement li = (HTMLElement)document.CreateElement("li");
                    HTMLElement a = (HTMLElement)document.CreateElement("a");
                    a.SetAttribute("href", "#" + headingId);
                    a.TextContent = heading.TextContent;
                    li.AppendChild(a);
                    ul.AppendChild(li);
                }
            }

            // Insert TOC at the beginning of the body
            if (document.Body != null)
            {
                document.Body.InsertBefore(nav, document.Body.FirstChild);
            }

            // Convert to PDF
            PdfSaveOptions options = new PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}