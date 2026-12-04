// Generate heading IDs, insert TOC, add CSS break-after: page, render HTML to PNG with FitToContentWidth, save as ids_toc_break_fitwidth.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with headings
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Sample Document</title>
</head>
<body>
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

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Generate IDs for headings and build TOC entries
            var tocList = document.CreateElement("ul");
            int headingCounter = 1;
            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            foreach (string tag in headingTags)
            {
                HTMLCollection headings = document.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    Element heading = headings[i];
                    string existingId = heading.GetAttribute("id");
                    if (string.IsNullOrEmpty(existingId))
                    {
                        string newId = $"heading{headingCounter++}";
                        heading.SetAttribute("id", newId);
                        existingId = newId;
                    }

                    // Create TOC entry
                    Element li = document.CreateElement("li");
                    Element a = document.CreateElement("a");
                    a.SetAttribute("href", $"#{existingId}");
                    // Set link text
                    a.TextContent = heading.TextContent;
                    li.AppendChild(a);
                    tocList.AppendChild(li);
                }
            }

            // Insert TOC at the beginning of the body
            HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                Element body = bodies[0];
                Element nav = document.CreateElement("nav");
                nav.AppendChild(tocList);
                body.InsertBefore(nav, body.FirstChild);
            }

            // Add CSS rule for page break after headings
            HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                Element head = heads[0];
                Element style = document.CreateElement("style");
                // Cast to HTMLElement to set InnerHTML
                Aspose.Html.HTMLElement styleHtml = (Aspose.Html.HTMLElement)style;
                styleHtml.InnerHTML = "h1, h2, h3, h4, h5, h6 { break-after: page; }";
                head.AppendChild(style);
            }

            // Prepare rendering options
            ImageRenderingOptions opt = new ImageRenderingOptions();
            opt.PageSetup.PageLayoutOptions = PageLayoutOptions.FitToContentWidth | PageLayoutOptions.FitToContentHeight;
            opt.HorizontalResolution = 96;
            opt.VerticalResolution = 96;

            // Output file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ids_toc_break_fitwidth.png");

            // Render to PNG
            ImageDevice device = new ImageDevice(opt, outputPath);
            document.RenderTo(device);

            Console.WriteLine($"Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}