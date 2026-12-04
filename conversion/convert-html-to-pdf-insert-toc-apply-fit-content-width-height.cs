// Convert HTML to PDF after inserting TOC and applying FitToContentWidth and FitToContentHeight flags, save as toc_cropped.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML content
            string htmlContent = @"
<html>
<head><title>Sample Document</title></head>
<body>
<h1 id='h1'>Main Title</h1>
<p>Some introduction text.</p>
<h2 id='h2'>Section 1</h2>
<p>Details of section 1.</p>
<h2 id='h3'>Section 2</h2>
<p>Details of section 2.</p>
<h3 id='h4'>Subsection 2.1</h3>
<p>More details.</p>
</body>
</html>";

            // Create HTMLDocument from string (use two‑argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Build Table of Contents
            Aspose.Html.Dom.Element body = document.Body;
            Aspose.Html.Dom.Element tocDiv = document.CreateElement("div");
            tocDiv.SetAttribute("id", "toc");
            Aspose.Html.Dom.Element tocHeader = document.CreateElement("h2");
            tocHeader.TextContent = "Table of Contents";
            tocDiv.AppendChild(tocHeader);
            Aspose.Html.Dom.Element tocList = document.CreateElement("ul");
            tocDiv.AppendChild(tocList);

            // Insert TOC at the beginning of the body
            body.InsertBefore(tocDiv, body.FirstChild);

            // Find all heading elements (h1‑h6) and add entries to the TOC
            for (int level = 1; level <= 6; level++)
            {
                string tagName = "h" + level;
                Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tagName);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.Dom.Element heading = (Aspose.Html.Dom.Element)headings[i];
                    string id = heading.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        // Ensure each heading has an id for linking
                        id = "heading_" + Guid.NewGuid().ToString("N");
                        heading.SetAttribute("id", id);
                    }

                    Aspose.Html.Dom.Element li = document.CreateElement("li");
                    Aspose.Html.Dom.Element a = document.CreateElement("a");
                    a.SetAttribute("href", "#" + id);
                    a.TextContent = heading.TextContent;
                    li.AppendChild(a);
                    tocList.AppendChild(li);
                }
            }

            // Set PDF rendering options with FitToContent flags
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            renderOptions.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth | Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            // Output PDF path
            string outputPath = "toc_cropped.pdf";

            // Render to PDF
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(renderOptions, outputPath);
            document.RenderTo(pdfDevice);
            pdfDevice.Dispose();

            Console.WriteLine("PDF generated successfully: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}