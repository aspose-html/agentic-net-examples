// Convert HTML to PDF after inserting TOC and setting AnyPage custom size, save as toc_anypage.pdf.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "toc_anypage.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample Document</title>
</head>
<body>
    <h1>Introduction</h1>
    <p>This is the introduction.</p>
    <h2>Section One</h2>
    <p>Details of section one.</p>
    <h3>Subsection A</h3>
    <p>Details of subsection A.</p>
    <h2>Section Two</h2>
    <p>Details of section two.</p>
</body>
</html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create TOC container
            Aspose.Html.HTMLElement tocDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            tocDiv.SetAttribute("id", "toc");
            Aspose.Html.HTMLElement tocHeader = (Aspose.Html.HTMLElement)document.CreateElement("h2");
            tocHeader.TextContent = "Table of Contents";
            tocDiv.AppendChild(tocHeader);
            Aspose.Html.HTMLElement tocList = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            tocDiv.AppendChild(tocList);

            // Find all heading elements
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            for (int i = 0; i < headings.Length; i++)
            {
                var heading = headings[i] as Aspose.Html.HTMLElement;
                if (heading == null) continue;

                // Ensure the heading has an id
                string headingId = heading.GetAttribute("id");
                if (string.IsNullOrEmpty(headingId))
                {
                    headingId = "heading_" + i;
                    heading.SetAttribute("id", headingId);
                }

                // Create list item with link
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                Aspose.Html.HTMLElement a = (Aspose.Html.HTMLElement)document.CreateElement("a");
                a.SetAttribute("href", "#" + headingId);
                a.TextContent = heading.TextContent;
                li.AppendChild(a);
                tocList.AppendChild(li);
            }

            // Insert TOC at the beginning of the body
            if (document.Body.FirstChild != null)
                document.Body.InsertBefore(tocDiv, document.Body.FirstChild);
            else
                document.Body.AppendChild(tocDiv);

            // Set custom page size (8.5 x 11 inches) with zero margin
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5f),
                Aspose.Html.Drawing.Length.FromInches(11f));
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(0);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}