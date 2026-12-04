// Insert TOC and PDF bookmarks into index.html, then convert to PDF and save as index_complete.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "index.html";
            string outputPath = "index_complete.pdf";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Document</title></head>
<body>
<h1>Introduction</h1>
<p>This is an introduction.</p>
<h2>Section One</h2>
<p>Content of section one.</p>
<h2>Section Two</h2>
<p>Content of section two.</p>
<h3>Subsection</h3>
<p>Details of subsection.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create TOC container
            Aspose.Html.HTMLElement tocDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            Aspose.Html.HTMLElement tocHeader = (Aspose.Html.HTMLElement)document.CreateElement("h2");
            tocHeader.InnerHTML = "Table of Contents";
            tocDiv.AppendChild(tocHeader);
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            tocDiv.AppendChild(ul);

            // Find all heading elements
            Aspose.Html.Collections.NodeList headingNodes = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            int headingIndex = 1;
            foreach (Node node in headingNodes)
            {
                Aspose.Html.HTMLElement heading = node as Aspose.Html.HTMLElement;
                if (heading == null)
                    continue;

                // Ensure each heading has a unique id
                string id = heading.Id;
                if (string.IsNullOrEmpty(id))
                {
                    id = "heading_" + headingIndex;
                    heading.Id = id;
                }

                // Create list item with link to the heading
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                Aspose.Html.HTMLElement a = (Aspose.Html.HTMLElement)document.CreateElement("a");
                a.SetAttribute("href", "#" + id);
                a.InnerHTML = heading.TextContent;
                li.AppendChild(a);
                ul.AppendChild(li);

                headingIndex++;
            }

            // Insert TOC at the beginning of the body
            Node firstBodyChild = document.Body.FirstChild;
            document.Body.InsertBefore(tocDiv, firstBodyChild);

            // Convert to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}