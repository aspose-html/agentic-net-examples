// Convert HTML to PDF after inserting visible table of contents and save as toc.pdf.

using System;
using System.IO;
using Aspose.Html;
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
            string inputPath = "sample.html";
            string outputDir = "output";
            string outputPdf = Path.Combine(outputDir, "toc.pdf");

            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample Document</title></head>
<body>
<h1>Introduction</h1>
<p>Welcome to the sample document.</p>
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

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create TOC container
            Aspose.Html.HTMLElement tocDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            tocDiv.SetAttribute("id", "toc");
            Aspose.Html.HTMLElement tocHeader = (Aspose.Html.HTMLElement)document.CreateElement("h2");
            tocHeader.TextContent = "Table of Contents";
            tocDiv.AppendChild(tocHeader);
            Aspose.Html.HTMLElement tocList = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            tocDiv.AppendChild(tocList);

            // Find all heading elements (h1-h6)
            for (int level = 1; level <= 6; level++)
            {
                string tagName = "h" + level;
                HTMLCollection headings = document.GetElementsByTagName(tagName);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                    // Ensure each heading has an id
                    string id = heading.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        id = "heading_" + Guid.NewGuid().ToString("N");
                        heading.SetAttribute("id", id);
                    }

                    // Create list item with link
                    Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                    Aspose.Html.HTMLElement a = (Aspose.Html.HTMLElement)document.CreateElement("a");
                    a.SetAttribute("href", "#" + id);
                    a.TextContent = heading.TextContent;
                    li.AppendChild(a);
                    tocList.AppendChild(li);
                }
            }

            // Insert TOC at the beginning of the body
            if (document.Body.FirstChild != null)
            {
                document.Body.InsertBefore(tocDiv, document.Body.FirstChild);
            }
            else
            {
                document.Body.AppendChild(tocDiv);
            }

            // Convert to PDF
            PdfSaveOptions options = new PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPdf);

            Console.WriteLine("PDF generated successfully at: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}