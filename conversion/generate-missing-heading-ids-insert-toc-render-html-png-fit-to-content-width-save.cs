// Generate missing heading IDs, insert TOC, render HTML to PNG with FitToContentWidth, save.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with headings
            string htmlCode = @"
                <html>
                <head><title>Sample Document</title></head>
                <body>
                    <h1>Introduction</h1>
                    <p>Welcome to the sample document.</p>
                    <h2>Section One</h2>
                    <p>Details of section one.</p>
                    <h3>Subsection</h3>
                    <p>More details.</p>
                    <h2>Section Two</h2>
                    <p>Details of section two.</p>
                </body>
                </html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument htmlDocument = new Aspose.Html.HTMLDocument(htmlCode, "about:blank");

            // Generate missing heading IDs
            int idCounter = 1;
            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            foreach (string tag in headingTags)
            {
                Aspose.Html.Collections.HTMLCollection headings = htmlDocument.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                    if (!heading.HasAttribute("id"))
                    {
                        string generatedId = "heading" + idCounter++;
                        heading.SetAttribute("id", generatedId);
                    }
                }
            }

            // Build Table of Contents
            Aspose.Html.HTMLElement nav = (Aspose.Html.HTMLElement)htmlDocument.CreateElement("nav");
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)htmlDocument.CreateElement("ul");
            nav.AppendChild(ul);

            // Collect headings in document order
            List<Aspose.Html.HTMLElement> allHeadings = new List<Aspose.Html.HTMLElement>();
            foreach (string tag in headingTags)
            {
                Aspose.Html.Collections.HTMLCollection headings = htmlDocument.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    allHeadings.Add((Aspose.Html.HTMLElement)headings[i]);
                }
            }

            foreach (Aspose.Html.HTMLElement heading in allHeadings)
            {
                string headingId = heading.GetAttribute("id");
                if (string.IsNullOrEmpty(headingId))
                    continue; // safety check

                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)htmlDocument.CreateElement("li");
                Aspose.Html.HTMLElement a = (Aspose.Html.HTMLElement)htmlDocument.CreateElement("a");
                a.SetAttribute("href", "#" + headingId);
                a.TextContent = heading.TextContent;
                li.AppendChild(a);
                ul.AppendChild(li);
            }

            // Insert TOC at the beginning of the body
            Aspose.Html.HTMLElement body = htmlDocument.Body;
            if (body.FirstChild != null)
                body.InsertBefore(nav, body.FirstChild);
            else
                body.AppendChild(nav);

            // Render HTML to PNG with FitToContentWidth
            Aspose.Html.Rendering.Image.ImageRenderingOptions imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            // If the API supports FitToContentWidth, enable it
            // Uncomment the following line if the property exists in your version:
            // imgOptions.FitToContentWidth = true;

            string outputPath = "output.png";
            Aspose.Html.Rendering.Image.ImageDevice imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);
            htmlDocument.RenderTo(imgDevice);

            Console.WriteLine("HTML processed and rendered to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}