// Load HTML, generate heading IDs, insert TOC, render to PNG with AnyPage size and FitToContentHeight, save.

using System;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML
            string htmlContent = "<html><head><title>Sample</title></head><body><h1>Introduction</h1><p>Welcome to the document.</p><h2>Section 1</h2><p>Details...</p><h2>Section 2</h2><p>More details...</p></body></html>";

            // Load document from inline HTML
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Generate IDs for headings
            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            foreach (string tag in headingTags)
            {
                Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                    if (string.IsNullOrEmpty(heading.Id))
                    {
                        heading.Id = $"heading_{tag}_{i + 1}";
                    }
                }
            }

            // Build Table of Contents
            StringBuilder tocBuilder = new StringBuilder();
            tocBuilder.Append("<ul>");
            foreach (string tag in headingTags)
            {
                Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                    string text = heading.TextContent ?? "";
                    string id = heading.Id;
                    tocBuilder.Append($"<li><a href=\"#{id}\">{System.Net.WebUtility.HtmlEncode(text)}</a></li>");
                }
            }
            tocBuilder.Append("</ul>");

            // Insert TOC at the beginning of the body
            Aspose.Html.HTMLElement nav = (Aspose.Html.HTMLElement)document.CreateElement("nav");
            nav.InnerHTML = tocBuilder.ToString();
            if (document.Body.FirstChild != null)
            {
                document.Body.InsertBefore(nav, document.Body.FirstChild);
            }
            else
            {
                document.Body.AppendChild(nav);
            }

            // Rendering options: AnyPage size and FitToContentHeight
            Aspose.Html.Rendering.Image.ImageRenderingOptions imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            imgOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));
            imgOptions.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            // Output path
            string outputPath = "output.png";

            // Render to PNG
            Aspose.Html.Rendering.Image.ImageDevice imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);
            document.RenderTo(imgDevice);

            System.Console.WriteLine("Rendering completed. Image saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}